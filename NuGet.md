# Zellwo SDK for .NET

Use all 18 Zellwo Basic API operations from a .NET 8 or later backend. Keep the integration token on your server. Replace `acme` with your workspace slug.

## Quickstart

This example creates or updates a contact.

```csharp
using Zellwo;

var token = Environment.GetEnvironmentVariable("ZELLWO_TOKEN")
    ?? throw new InvalidOperationException("Set ZELLWO_TOKEN");
using var client = new ZellwoClient("acme", token);
var contact = await client.Contacts.UpsertAsync(new ContactInput
{
    ExternalId = "shop-42",
    Email = "alex@example.com",
    EmailVerified = false
});
Console.WriteLine(contact.Id);
```

## ASP.NET Core

Register the typed client in Program.cs, then inject `ZellwoClient` into your endpoint or service. The registration uses `IHttpClientFactory`.

```csharp
using Zellwo;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddZellwo("acme", builder.Configuration["ZELLWO_TOKEN"]
    ?? throw new InvalidOperationException("Set ZELLWO_TOKEN"));
var app = builder.Build();
```

Pass a request cancellation token to any method with `cancellationToken: ct`. For background work, reuse one client per workspace. Replace the client when rotating the token. If supplying your own HttpClient, disable redirects, cookies and sensitive URL logging. The caller owns a supplied client.

## Working with the client

- Identify a contact by external ID, email or phone. Set verification flags to false for unverified input.
- Omit fields to keep their values. Assign null to a nullable product field to clear it. Use decimal strings for prices.
- Events require active widget keys and can trigger automations. Use Unix milliseconds for timestamps. Set custom properties through `Extra`. A batch accepts 1–100 events.
- Use `Limit` and `Offset` on conversation queries. Advance by the number of items received and stop at an empty page.
- Writes have one SDK attempt. Messages and replies can reach customers. Check `Sent` and `Reason`. For an intentional replay of a keyed send or recording, use the same body and idempotency key.
- Reads retry transient network failures and HTTP 429, 500, 502, 503 or 504 up to twice. The default timeout is ten seconds per attempt. Longer Retry-After hints return the error to the caller.
- Catch `ZellwoException` for HTTP failures and inspect `StatusCode`, `Detail` and `Field`. Transport failures use `HttpRequestException`. Cancellation and timeouts use `OperationCanceledException`.

[SDK guide](https://www.zellwo.com/docs/sdk/) · [Basic API reference](https://www.zellwo.com/docs/api/) · [Examples](https://github.com/zellwo/zellwo-dotnet/tree/main/examples)
