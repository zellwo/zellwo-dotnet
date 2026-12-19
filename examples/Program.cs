using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Zellwo;

using var http = new HttpClient(new OfflineWorkspace());
using var client = new ZellwoClient("acme", "fake-token", http);
var contact = await client.Contacts.UpsertAsync(new ContactInput
{
    ExternalId = "shop-42",
    Email = "alex@example.com",
    EmailVerified = false
});
await client.Events.LogAsync(new IngestEvent
{
    Event = "purchase",
    ExternalId = contact.ExternalId,
    Extra = { ["order_id"] = "order-93", ["amount"] = 49.95m, ["currency"] = "EUR" }
});
var page = await client.Conversations.ListAsync(new ConversationsListQuery
{
    ExternalId = contact.ExternalId,
    Limit = 10
});
Console.WriteLine($"Conversations: {page.Count}");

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

sealed class OfflineWorkspace : HttpMessageHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        if (request.RequestUri!.AbsolutePath == "/api/v1/events")
        {
            var purchase = await request.Content!.ReadFromJsonAsync<JsonElement>(ct);
            if (purchase.GetProperty("amount").GetDecimal() != 49.95m) throw new InvalidOperationException();
            return new(HttpStatusCode.NoContent);
        }
        var file = (request.Method.Method, request.RequestUri.AbsolutePath) switch
        {
            ("PUT", "/api/v1/contacts") => "upsert_contact",
            ("GET", "/api/v1/conversations") => "list_conversations",
            ("POST", "/api/v1/conversations") => "record_conversation",
            ("PUT", "/api/v1/articles") => "upsert_article",
            _ => throw new InvalidOperationException("Unexpected API request")
        };
        var fixture = await File.ReadAllTextAsync(Path.Combine("contract", "cases", file + ".json"), ct);
        var response = JsonSerializer.Deserialize<JsonElement>(fixture).GetProperty("responses")[0];
        return new((HttpStatusCode)response.GetProperty("status").GetInt32()) { Content = JsonContent.Create(response.GetProperty("body")) };
    }
}
