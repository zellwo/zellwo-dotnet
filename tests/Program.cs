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
        Check(request.Headers.UserAgent.ToString() == "zellwo-dotnet/0.3.0", "version");
        var query = new JsonObject();
        foreach (var pair in uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = pair.Split('=', 2);
            query.Add(parts[0], WebUtility.UrlDecode(parts[1]));
        }
        Check(JsonNode.DeepEquals(query, expected["query"]), "query");
        if (request.Method != HttpMethod.Get)
        {
            Check(request.Version == HttpVersion.Version11 && request.VersionPolicy == HttpVersionPolicy.RequestVersionExact, "write protocol");
            Check(request.Headers.ExpectContinue == false && request.Content != null, "write replay protection");
        }
        var text = request.Content == null ? "" : await request.Content.ReadAsStringAsync();
        var body = text.Length == 0 ? null : JsonNode.Parse(text);
        Check(JsonNode.DeepEquals(body, expected["body"]), "body: " + body);
    }

    static bool MatchesResponse(JsonNode? actual, JsonNode? expected)
    {
        if (actual is JsonObject fields && expected is JsonObject data)
            return data.All(pair => fields.TryGetPropertyValue(pair.Key, out var value) && MatchesResponse(value, pair.Value))
                && fields.All(pair => pair.Value == null || data.ContainsKey(pair.Key));
        if (actual is JsonArray items && expected is JsonArray rows)
            return items.Count == rows.Count && items.Zip(rows).All(pair => MatchesResponse(pair.First, pair.Second));
        return JsonNode.DeepEquals(actual, expected);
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
            Check((int)status < 300 && MatchesResponse(JsonSerializer.SerializeToNode(result, Options), reply["body"]), path);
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
        try
        {
            await cancelClient.Contacts.GetAsync(cancellationToken: source.Token);
            throw new InvalidOperationException("Expected a cancellation");
        }
        catch (OperationCanceledException error) { Check(error.CancellationToken == source.Token, "the caller's token"); }
        foreach (var origin in new[] { "https://host/path", "http://host", "https://user@host", "https://host?key=value" })
            await Expect<ArgumentException>(() => Task.FromResult(new ZellwoClient(origin, "test")));
    }

    static async Task RawRequests()
    {
        var reply = new HttpResponseMessage();
        var sent = "";
        var handler = new Mock(async (request, _) =>
        {
            Check(request.Headers.Authorization?.ToString() == "Bearer test-token", "request authorization");
            sent = $"{request.Method} {request.RequestUri!.AbsoluteUri} {(request.Content == null ? "" : await request.Content.ReadAsStringAsync())}";
            return reply;
        });
        using var http = new HttpClient(handler);
        using var client = new ZellwoClient("acme", "test-token", http);
        foreach (var (status, text) in new[] { (200, "{\"id\":1}"), (202, "[{\"id\":1}]"), (204, ""), (200, "") })
        {
            reply = new((HttpStatusCode)status) { Content = new StringContent(text, Encoding.UTF8, "application/json") };
            var result = await client.RequestAsync(HttpMethod.Get, "/api/v1/contacts", [new("q", "a+b"), new("tag", "x"), new("tag", "y"), new("skip", null)]);
            Check((result?.GetRawText() ?? "") == text, $"request answer {status}");
            Check(sent == "GET https://acme.zellwo.com/api/v1/contacts?q=a%2Bb&tag=x&tag=y ", "request URL: " + sent);
        }
        var calls = handler.Calls;
        reply = new(HttpStatusCode.ServiceUnavailable) { Content = new StringContent("{\"detail\":\"Refused\",\"field\":\"email\"}", Encoding.UTF8, "application/json") };
        try
        {
            await client.RequestAsync(HttpMethod.Post, "/api/v1/contacts", body: new Dictionary<string, object?> { ["id"] = 1, ["due_at"] = null });
            throw new InvalidOperationException("Expected a refusal");
        }
        catch (ZellwoException error)
        {
            Check(((int)error.StatusCode!, error.Detail, error.Field) == (503, "Refused", "email"), "request refusal");
            Check(handler.Calls == calls + 1 && sent.EndsWith("{\"id\":1,\"due_at\":null}"), "request writes once: " + sent);
        }
        calls = handler.Calls;
        foreach (var path in new[] { "https://other.example.com/api/x", "//other.example.com/api/x", "/other", "/api", "/api/../admin", "/api/v1/..", "/api/%2e%2E/admin", "/api/v1/.%2e%2fadmin", "/api/x%5c..%5cadmin", "/api/x\\..\\admin", "/api/x?a=1", "/api/x#a", "/api/x y", "/api/x%2", "/api/x\n" })
            await Expect<ArgumentException>(() => client.RequestAsync(HttpMethod.Get, path));
        Check(handler.Calls == calls, "a refused path is never sent");
    }

    static async Task Timeouts()
    {
        var services = new ServiceCollection();
        services.AddZellwo("acme", "test-token").ConfigureHttpClient(http => http.Timeout = TimeSpan.FromMilliseconds(20))
            .ConfigurePrimaryHttpMessageHandler(() => new Mock(async (_, ct) =>
            {
                await Task.Delay(200, ct);
                return new(HttpStatusCode.OK) { Content = new StringContent("[]", Encoding.UTF8, "application/json") };
            }));
        using var provider = services.BuildServiceProvider();
        using var client = provider.GetRequiredService<ZellwoClient>();
        try
        {
            await client.Contacts.UpsertAsync(new() { ExternalId = "42" });
            throw new InvalidOperationException("Expected the registered timeout");
        }
        catch (TaskCanceledException error) { Check(error.InnerException is TimeoutException, "timeout cause"); }
        var result = await client.RequestAsync(HttpMethod.Get, "/api/v1/contacts", timeout: TimeSpan.FromSeconds(30));
        Check(result?.GetRawText() == "[]", "a longer timeout per call");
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
        await RawRequests();
        await Timeouts();
        Console.WriteLine($"{cases.Length} shared fixtures and transport checks passed.");
    }
}
