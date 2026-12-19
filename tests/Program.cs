using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Microsoft.Extensions.DependencyInjection;
using Zellwo;

sealed class Mock(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send) : HttpMessageHandler
{
    internal int Calls { get; private set; }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        Calls++;
        return send(request, ct);
    }
}

static partial class Checks
{
    static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        NumberHandling = JsonNumberHandling.AllowReadingFromString
    };

    static T Read<T>(JsonNode node) => node.Deserialize<T>(Options)!;

    static void Check(bool success, string reason)
    {
        if (!success) throw new InvalidOperationException(reason);
    }

    static async Task VerifyRequest(HttpRequestMessage request, JsonNode expected)
    {
        var uri = request.RequestUri!;
        Check(uri.GetLeftPart(UriPartial.Authority) == "https://acme.zellwo.com", "origin");
        Check(request.Method.Method == (string?)expected["method"] && uri.AbsolutePath == (string?)expected["path"], "route");
        Check(request.Headers.Authorization?.ToString() == "Bearer test-token", "authorization");
        Check(request.Headers.UserAgent.ToString() == "zellwo-dotnet/0.1.0", "version");
        var query = new JsonObject();
        foreach (var pair in uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = pair.Split('=', 2);
            query.Add(parts[0], WebUtility.UrlDecode(parts[1]));
        }
        Check(JsonNode.DeepEquals(query, expected["query"]), "query");
        var body = request.Content == null ? null : JsonNode.Parse(await request.Content.ReadAsStringAsync());
        Check(JsonNode.DeepEquals(body, expected["body"]), "body: " + body);
    }

    static async Task Fixture(string path)
    {
        var fixture = JsonNode.Parse(File.ReadAllText(path))!;
        var reply = fixture["responses"]![0]!;
        var status = (HttpStatusCode)reply["status"]!.GetValue<int>();
        var handler = new Mock(async (request, _) =>
        {
            await VerifyRequest(request, fixture["request"]!);
            var result = new HttpResponseMessage(status);
            if (reply["body"] is JsonNode content) result.Content = new StringContent(content.ToJsonString(), Encoding.UTF8, "application/json");
            return result;
        });
        using var http = new HttpClient(handler);
        using var client = new ZellwoClient("acme", "test-token", http);
        try
        {
            var result = await Dispatch(client, fixture);
            Check((int)status < 300 && JsonNode.DeepEquals(JsonSerializer.SerializeToNode(result, Options), reply["body"]), path);
        }
        catch (ZellwoException error)
        {
            Check(error.StatusCode == status && error.Detail == (string?)reply["body"]!["detail"] && error.Field == (string?)reply["body"]!["field"], path);
        }
        Check(handler.Calls == (int)fixture["expect"]!["attempts"]!, path);
    }

    static async Task Expect<T>(Func<Task> action) where T : Exception
    {
        try { await action(); }
        catch (T) { return; }
        throw new InvalidOperationException($"Expected {typeof(T).Name}");
    }

    static async Task Transport()
    {
        var handler = new Mock((_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)));
        var services = new ServiceCollection();
        services.AddZellwo("acme", "test-token").ConfigurePrimaryHttpMessageHandler(() => handler);
        using var provider = services.BuildServiceProvider();
        using var client = provider.GetRequiredService<ZellwoClient>();
        await Expect<ZellwoException>(() => client.Contacts.GetAsync());
        Check(handler.Calls == 3, "bounded read retries");
        await Expect<ZellwoException>(() => client.Contacts.UpsertAsync(new() { ExternalId = "42" }));
        Check(handler.Calls == 4, "write attempted once");
        await Expect<ArgumentOutOfRangeException>(() => client.Events.LogBatchAsync([]));
        await Expect<ArgumentOutOfRangeException>(() => client.Events.LogBatchAsync(new IngestEvent[101]));
        Check(handler.Calls == 4, "rejected batches");
        using var http = new HttpClient(new Mock(async (_, ct) => { await Task.Delay(-1, ct); return new(); }));
        using var cancelClient = new ZellwoClient("acme", "test-token", http);
        using var source = new CancellationTokenSource(30);
        await Expect<OperationCanceledException>(() => cancelClient.Contacts.GetAsync(cancellationToken: source.Token));
        foreach (var origin in new[] { "https://host/path", "http://host", "https://user@host", "https://host?key=value" })
            await Expect<ArgumentException>(() => Task.FromResult(new ZellwoClient(origin, "test")));
    }

    static async Task Main(string[] args)
    {
        var cases = Directory.GetFiles(args[0], "*.json");
        Check(cases.Length > 0, "missing fixtures");
        foreach (var path in cases)
        {
            Console.WriteLine(Path.GetFileName(path));
            await Fixture(path);
        }
        await Transport();
        Console.WriteLine($"{cases.Length} shared fixtures and transport checks passed.");
    }
}
