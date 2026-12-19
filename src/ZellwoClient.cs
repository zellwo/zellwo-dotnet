using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;

namespace Zellwo;

/// <summary>API refusal, with the HTTP status and optional field name from the Basic API.</summary>
public sealed class ZellwoException(HttpStatusCode status, string detail, string? field)
    : HttpRequestException(detail, null, status)
{
    public string Detail { get; } = detail;
    public string? Field { get; } = field;
}

/// <summary>One reusable, server-side Basic API client per workspace.</summary>
public sealed class ZellwoClient : IDisposable
{
    private readonly HttpClient http;
    private readonly Uri origin;
    private readonly AuthenticationHeaderValue authorization;
    private readonly bool ownsClient;

    public ContactsResource Contacts { get; }
    public AudiencesResource Audiences { get; }
    public ArticlesResource Articles { get; }
    public TasksResource Tasks { get; }
    public CampaignsResource Campaigns { get; }
    public CompaniesResource Companies { get; }
    public ProductsResource Products { get; }
    public EventsResource Events { get; }
    public MessagesResource Messages { get; }
    public ConversationsResource Conversations { get; }

    public ZellwoClient(string workspace, string token, HttpClient? httpClient = null)
    {
        origin = Wire.Origin(workspace);
        if (string.IsNullOrEmpty(token) || token.Any(c => c < 33 || c > 126))
            throw new ArgumentException("Expected a server integration token.", nameof(token));
        authorization = new AuthenticationHeaderValue("Bearer", token);
        ownsClient = httpClient == null;
        http = httpClient ?? new HttpClient(Handler()) { Timeout = TimeSpan.FromSeconds(10) };
        Contacts = new(this);
        Audiences = new(this);
        Articles = new(this);
        Tasks = new(this);
        Campaigns = new(this);
        Companies = new(this);
        Products = new(this);
        Events = new(this);
        Messages = new(this);
        Conversations = new(this);
    }

    internal static HttpMessageHandler Handler() => new SocketsHttpHandler
    {
        AllowAutoRedirect = false, UseCookies = false, PooledConnectionLifetime = TimeSpan.FromMinutes(5)
    };

    public void Dispose()
    {
        if (ownsClient) http.Dispose();
    }

    private HttpRequestMessage Request(HttpMethod method, string path, object? body)
    {
        var request = new HttpRequestMessage(method, new Uri(origin, path));
        request.Headers.Authorization = authorization;
        request.Headers.Accept.Add(new("application/json"));
        request.Headers.UserAgent.ParseAdd("zellwo-dotnet/0.2.0");
        if (body != null) request.Content = JsonContent.Create(body, body.GetType(), options: Wire.Json);
        if (method != HttpMethod.Get)
        {
            request.Version = HttpVersion.Version11;
            request.VersionPolicy = HttpVersionPolicy.RequestVersionExact;
            request.Headers.ExpectContinue = false;
            request.Content ??= new ByteArrayContent([]);
        }
        return request;
    }

    internal async Task<T> SendAsync<T>(HttpMethod method, string route, object? query, object? body, CancellationToken ct, params int[] expected)
    {
        var path = route + Wire.Query(query);
        var retries = method == HttpMethod.Get ? 2 : 0;
        for (var attempt = 0; ; attempt++)
        {
            using var request = Request(method, path, body);
            var delay = TimeSpan.FromMilliseconds(Random.Shared.Next(100, 250) << attempt);
            HttpResponseMessage response;
            try
            {
                response = await http.SendAsync(request, ct).ConfigureAwait(false);
            }
            catch (Exception error) when (attempt < retries && !ct.IsCancellationRequested && error is HttpRequestException or TaskCanceledException)
            {
                await Task.Delay(delay, ct).ConfigureAwait(false);
                continue;
            }

            using (response)
            {
                var hint = response.Headers.RetryAfter;
                delay = hint?.Delta ?? hint?.Date - DateTimeOffset.UtcNow ?? delay;
                if (attempt >= retries || (int)response.StatusCode is not (429 or 500 or 502 or 503 or 504) || delay > TimeSpan.FromSeconds(10))
                    return await Decode<T>(response, expected, ct).ConfigureAwait(false);
            }
            if (delay > TimeSpan.Zero) await Task.Delay(delay, ct).ConfigureAwait(false);
        }
    }

    private sealed record Failure(string? Detail, string? Field);

    private static async Task<T> Decode<T>(HttpResponseMessage response, int[] expected, CancellationToken ct)
    {
        if (!response.IsSuccessStatusCode)
        {
            Failure? error = null;
            try { error = await response.Content.ReadFromJsonAsync<Failure>(Wire.Json, ct).ConfigureAwait(false); }
            catch (JsonException) { }
            throw new ZellwoException(response.StatusCode, error?.Detail ?? "Unexpected HTTP response.", error?.Field);
        }
        if (!expected.Contains((int)response.StatusCode)) throw new JsonException("Unexpected success status.");
        if (response.StatusCode == HttpStatusCode.NoContent) return default!;
        return await response.Content.ReadFromJsonAsync<T>(Wire.Json, ct).ConfigureAwait(false)
            ?? throw new JsonException("Empty response.");
    }
}

public static class ZellwoServiceCollectionExtensions
{
    /// <summary>Register a typed client backed by IHttpClientFactory.</summary>
    public static IHttpClientBuilder AddZellwo(this IServiceCollection services, string workspace, string token)
    {
        var builder = services.AddHttpClient("Zellwo", http => http.Timeout = TimeSpan.FromSeconds(10))
            .ConfigurePrimaryHttpMessageHandler(ZellwoClient.Handler)
            .RemoveAllLoggers();
        builder.AddTypedClient(http => new ZellwoClient(workspace, token, http));
        return builder;
    }
}
