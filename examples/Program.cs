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
        var file = request.Method == HttpMethod.Put ? "upsert_contact" : "list_conversations";
        var fixture = await File.ReadAllTextAsync(Path.Combine("contract", "cases", file + ".json"), ct);
        var body = JsonSerializer.Deserialize<JsonElement>(fixture).GetProperty("responses")[0].GetProperty("body");
        return new(HttpStatusCode.OK) { Content = JsonContent.Create(body) };
    }
}
