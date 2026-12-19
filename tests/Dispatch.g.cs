// Generated from the Zellwo Basic API by generate_csharp.py.
#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;

using System.Text.Json.Nodes;
using Zellwo;

static partial class Checks
{
    static async Task<object?> Dispatch(ZellwoClient client, JsonNode fixture)
    {
        var request = fixture["request"]!;
        switch (fixture["operationId"]!.GetValue<string>())
        {
            case "get_company": return await client.Companies.GetAsync(Read<CompaniesGetQuery>(request["query"]!));
            case "upsert_company": return await client.Companies.UpsertAsync(Read<CompanyInput>(request["body"]!));
            case "delete_contact": await client.Contacts.DeleteAsync(Read<ContactsDeleteQuery>(request["query"]!)); return null;
            case "get_contact": return await client.Contacts.GetAsync(Read<ContactsGetQuery>(request["query"]!));
            case "upsert_contact": return await client.Contacts.UpsertAsync(Read<ContactInput>(request["body"]!));
            case "remove_contact_from_list": return await client.Contacts.RemoveFromListAsync(fixture["pathParams"]!["list_id"]!.GetValue<string>(), Read<ContactsRemoveFromListQuery>(request["query"]!));
            case "add_contact_to_list": return await client.Contacts.AddToListAsync(fixture["pathParams"]!["list_id"]!.GetValue<string>(), Read<ListContactInput>(request["body"]!));
            case "list_conversations": return await client.Conversations.ListAsync(Read<ConversationsListQuery>(request["query"]!));
            case "record_conversation": return await client.Conversations.RecordAsync(Read<RecordConversationInput>(request["body"]!));
            case "get_conversation": return await client.Conversations.GetAsync(fixture["pathParams"]!["conversation_id"]!.GetValue<string>());
            case "reply_to_conversation": return await client.Conversations.ReplyAsync(fixture["pathParams"]!["conversation_id"]!.GetValue<string>(), Read<ConversationReplyInput>(request["body"]!));
            case "set_conversation_status": return await client.Conversations.SetStatusAsync(fixture["pathParams"]!["conversation_id"]!.GetValue<string>(), Read<ConversationStatusInput>(request["body"]!));
            case "log_event": await client.Events.LogAsync(Read<IngestEvent>(request["body"]!)); return null;
            case "log_events": await client.Events.LogBatchAsync(Read<IReadOnlyList<IngestEvent>>(request["body"]!)); return null;
            case "send_message": return await client.Messages.SendAsync(Read<MessageInput>(request["body"]!));
            case "delete_product": await client.Products.DeleteAsync(Read<ProductsDeleteQuery>(request["query"]!)); return null;
            case "get_product": return await client.Products.GetAsync(Read<ProductsGetQuery>(request["query"]!));
            case "upsert_product": return await client.Products.UpsertAsync(Read<ProductInput>(request["body"]!));
            default: throw new InvalidOperationException();
        }
    }
}
