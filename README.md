<p align="center">
  <a href="https://www.zellwo.com/">
    <picture>
      <source media="(prefers-color-scheme: dark)" srcset=".github/zellwo-dark.svg">
      <img src=".github/zellwo.svg" width="133" alt="Zellwo">
    </picture>
  </a>
</p>

<h1 align="center">C# SDK for .NET</h1>

<p align="center">Manage contacts, conversations, articles and newsletters with the Zellwo Basic API.</p>
<p align="center">
  <a href="https://github.com/zellwo/zellwo-dotnet/releases/tag/v0.3.0">v0.3.0</a> · .NET 8+ · <a href="LICENSE">MIT</a>
</p>
<p align="center">
  <a href="https://www.zellwo.com/docs/sdk/">SDK guide</a> ·
  <a href="https://www.zellwo.com/docs/api/">API reference</a> ·
  <a href="examples/">Examples</a> ·
  <a href="https://github.com/zellwo/zellwo-dotnet/releases">Changelog</a>
</p>

## What is Zellwo?

**TL;DR:** Zellwo runs support, sales and marketing for online shops in one place, on one customer profile.

- **Support:** an AI agent answers on chat, email and SMS from your catalogue, orders and help articles, and hands over to your team when it should.
- **Marketing:** segments, campaigns and newsletters to the right contacts, with ad audiences kept in sync.
- **CRM and analytics:** every conversation, order and visit lands on one contact, with traffic, conversions and revenue on top.
- **Connected:** shop apps, this SDK for your own backend, and MCP for assistants such as Claude and ChatGPT.

[See Zellwo](https://www.zellwo.com/)

## Installation

SDK 0.3.0 supports Zellwo Basic API 1.3.0 with 40 methods across 10 resources. Use a single request to save a signup, record a support form with a private note, publish an article or schedule a newsletter.

The typed methods call the Basic API. Each method sends one workspace request. Zellwo applies the same permissions, consent and delivery rules as the workspace UI. For a call without a typed method see [Any other API path](#any-other-api-path).

From a .NET 8 or later project directory, install [`Zellwo.Sdk`](https://www.nuget.org/packages/Zellwo.Sdk) from NuGet.

```sh
dotnet add package Zellwo.Sdk
```

Keep your integration token on the server. Set `ZELLWO_TOKEN` and replace `acme` with your workspace slug.

## Features

All methods support asynchronous calls and cancellation.

| Resource | Methods |
| --- | --- |
| `Contacts` | `GetAsync`, `SearchAsync`, `UpsertAsync`, `DeleteAsync`, `AddToListAsync`, `RemoveFromListAsync` |
| `Companies` | `GetAsync`, `SearchAsync`, `UpsertAsync`, `DeleteAsync` |
| `Conversations` | `ListAsync`, `GetAsync`, `RecordAsync`, `UpdateAsync`, `ReplyAsync`, `SetStatusAsync` |
| `Messages` | `SendAsync` |
| `Products` | `GetAsync`, `SearchAsync`, `UpsertAsync`, `DeleteAsync` |
| `Events` | `ListAsync`, `LogAsync`, `LogBatchAsync` |
| `Tasks` | `GetAsync`, `ListAsync`, `UpsertAsync`, `DeleteAsync` |
| `Articles` | `GetAsync`, `SearchAsync`, `UpsertAsync`, `DeleteAsync` |
| `Campaigns` | `GetAsync`, `ListAsync`, `UpsertAsync`, `SendAsync` |
| `Audiences` | `GetAsync`, `ListAsync`, `UpsertAsync`, `DeleteAsync` |

Default integration tokens lack Tasks, Marketing and Knowledge access. Use a token with the required area grants. Use `Campaigns.UpsertAsync` to save a draft or pause a newsletter. Call `Campaigns.SendAsync` with its name to launch it. Set `SendAt` to schedule delivery. Check campaign status by name after a timeout. Never retry a launch automatically.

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

## One-call workflows

Record the form text and a staff-only note together. Reuse the same key only when retrying the same submission. The incoming customer message can trigger automatic replies.

```csharp
var submission = await client.Conversations.RecordAsync(new()
{
    Contact = new() { ExternalId = "shop-42" },
    ExternalReference = "order:93",
    Subject = "Size",
    InternalNote = "Customer submitted a size check in My Orders.",
    Message = new() { Body = "Size check" },
    IdempotencyKey = "order:93:size"
});
Console.WriteLine($"Conversation {submission.Conversation.Number}, private note {submission.NoteId}");
```

Pass conversation number `3363` as a string when recording a private note. Conversation UUID strings work as well.

```csharp
await client.Messages.SendAsync(new MessageInput
{
    ConversationId = "3363",
    Body = "Address checked with the warehouse.",
    Internal = true
});
```

Save one language at a time. To add a translation, send the same external ID with a different language and the translated title and content. Publishing makes all saved languages public.

```csharp
var article = await client.Articles.UpsertAsync(new()
{
    ExternalId = "article-1",
    Title = "Shipping",
    Content = "Courier delivery",
    Category = "delivery",
    Language = "en",
    Published = true
});
Console.WriteLine($"Languages: {string.Join(", ", article.AvailableLanguages)}");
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

Pass a request cancellation token to any method with `cancellationToken: ct`. For background work, reuse one client per workspace. Replace the client when rotating the token. If supplying your own HttpClient, disable automatic write retries, redirects, cookies and sensitive URL logging. The caller owns a supplied client.

## Working with the client

- Identify a contact by external ID, email or phone. Set verification flags to false for unverified input.
- Omit fields to keep their values. Assign null to a nullable product field to clear it. Use decimal strings for prices.
- Events require active widget keys and can trigger automations. Use Unix milliseconds for timestamps. Set custom properties through `Extra`. A batch accepts 1–100 events.
- Use `Limit` and `Offset` on paged queries. Advance by the number of items received and stop at an empty page.
- Writes have one SDK attempt. Messages and replies can reach customers. Check `Sent` and `Reason`. Replay keyed contact sends and form submissions only with the same body and key. Check the conversation before repeating a reply or note.
- Reads retry transient network failures and HTTP 429, 500, 502, 503 or 504 up to twice. The default timeout is ten seconds per attempt. Longer Retry-After hints return the error to the caller.
- Catch `ZellwoException` for HTTP failures and inspect `StatusCode`, `Detail` and `Field`. Transport failures use `HttpRequestException`. Cancellation and timeouts use `OperationCanceledException`.

## Any other API path

`client.RequestAsync` calls any API path the token may use, over the same connection, token and error types as the typed methods.

```csharp
var page = await client.RequestAsync(HttpMethod.Get, "/api/v1/contacts",
    query: new Dictionary<string, string?> { ["q"] = "alex" }, timeout: TimeSpan.FromSeconds(30));
```

Paths and answers called this way are not covered by SDK versioning. See the [API reference](https://www.zellwo.com/docs/api/). The path starts with `/api/` and carries no host, query, fragment or `..` segment. Percent-encode its values. The answer is a `JsonElement` of any kind, or null when it is empty. `timeout` replaces the client's for each attempt of this call. An `HttpClient` you pass to the constructor keeps its own `Timeout` as the upper limit. Null properties of a body object are left out; use a dictionary to send an explicit null. Only GET is ever retried.

## Offline checks

Run these commands from the repository root with the .NET 8 SDK. They use mock responses and require no Zellwo token.

```sh
dotnet run --project tests -- contract/cases
dotnet run --project examples
```

## License

[MIT](LICENSE) © Zellwo.

---

<p align="center"><strong>Zellwo SDKs on GitHub</strong></p>
<p align="center">
  <a href="https://github.com/zellwo/zellwo-python"><img alt="" src="https://raw.githubusercontent.com/zellwo/zellwo-dotnet/v0.3.0/.github/sdk/python.svg" width="20" height="20" align="absmiddle">&nbsp;Python</a>
  <a href="https://github.com/zellwo/zellwo-node"><img alt="" src="https://raw.githubusercontent.com/zellwo/zellwo-dotnet/v0.3.0/.github/sdk/typescript.svg" width="20" height="20" align="absmiddle">&nbsp;TypeScript</a>
  <a href="https://github.com/zellwo/zellwo-php"><img alt="" src="https://raw.githubusercontent.com/zellwo/zellwo-dotnet/v0.3.0/.github/sdk/php.svg" width="20" height="20" align="absmiddle">&nbsp;PHP</a>
  <a href="https://github.com/zellwo/zellwo-go"><img alt="" src="https://raw.githubusercontent.com/zellwo/zellwo-dotnet/v0.3.0/.github/sdk/go.svg" width="20" height="20" align="absmiddle">&nbsp;Go</a>
  <a href="https://github.com/zellwo/zellwo-dotnet"><img alt="" src="https://raw.githubusercontent.com/zellwo/zellwo-dotnet/v0.3.0/.github/sdk/csharp.svg" width="20" height="20" align="absmiddle">&nbsp;C#</a>
</p>
