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
        switch ((fixture["binding"] ?? fixture["operationId"])!.GetValue<string>())
        {
            case "delete_article": await client.Articles.DeleteAsync(Read<ArticlesDeleteQuery>(request["query"]!)); return null;
            case "get_article": return await client.Articles.GetAsync(Read<ArticlesGetQuery>(request["query"]!));
            case "search_articles": return await client.Articles.SearchAsync(Read<ArticlesSearchQuery>(request["query"]!));
            case "upsert_article": return await client.Articles.UpsertAsync(Read<ArticleInput>(request["body"]!));
            case "delete_audience": await client.Audiences.DeleteAsync(Read<AudiencesDeleteQuery>(request["query"]!)); return null;
            case "get_audience": return await client.Audiences.GetAsync(Read<AudiencesGetQuery>(request["query"]!));
            case "list_audiences": return await client.Audiences.ListAsync(Read<AudiencesListQuery>(request["query"]!));
            case "upsert_audience": return await client.Audiences.UpsertAsync(Read<AudienceInput>(request["body"]!));
            case "get_campaign": return await client.Campaigns.GetAsync(Read<CampaignsGetQuery>(request["query"]!));
            case "list_campaigns": return await client.Campaigns.ListAsync(Read<CampaignsListQuery>(request["query"]!));
            case "send_campaign": return await client.Campaigns.SendAsync(Read<NewsletterSendInput>(request["body"]!));
            case "upsert_campaign": return await client.Campaigns.UpsertAsync(Read<NewsletterInput>(request["body"]!));
            case "delete_company": await client.Companies.DeleteAsync(Read<CompaniesDeleteQuery>(request["query"]!)); return null;
            case "get_company": return await client.Companies.GetAsync(Read<CompaniesGetQuery>(request["query"]!));
            case "search_companies": return await client.Companies.SearchAsync(Read<CompaniesSearchQuery>(request["query"]!));
            case "upsert_company": return await client.Companies.UpsertAsync(Read<CompanyInput>(request["body"]!));
            case "delete_contact": await client.Contacts.DeleteAsync(Read<ContactsDeleteQuery>(request["query"]!)); return null;
            case "get_contact": return await client.Contacts.GetAsync(Read<ContactsGetQuery>(request["query"]!));
            case "search_contacts": return await client.Contacts.SearchAsync(Read<ContactsSearchQuery>(request["query"]!));
            case "upsert_contact": return await client.Contacts.UpsertAsync(Read<ContactInput>(request["body"]!));
            case "remove_contact_from_list": return await client.Contacts.RemoveFromListAsync(fixture["pathParams"]!["list_id"]!.GetValue<string>(), Read<ContactsRemoveFromListQuery>(request["query"]!));
            case "add_contact_to_list": return await client.Contacts.AddToListAsync(fixture["pathParams"]!["list_id"]!.GetValue<string>(), Read<ListContactInput>(request["body"]!));
            case "list_conversations": return await client.Conversations.ListAsync(Read<ConversationsListQuery>(request["query"]!));
            case "record_conversation": return await client.Conversations.RecordAsync(Read<RecordConversationInput>(request["body"]!));
            case "update_conversation": return await client.Conversations.UpdateAsync(Read<ConversationUpdateInput>(request["body"]!));
            case "get_conversation": return await client.Conversations.GetAsync(fixture["pathParams"]!["conversation_id"]!.GetValue<string>());
            case "reply_to_conversation": return await client.Conversations.ReplyAsync(fixture["pathParams"]!["conversation_id"]!.GetValue<string>(), Read<ConversationReplyInput>(request["body"]!));
            case "set_conversation_status": return await client.Conversations.SetStatusAsync(fixture["pathParams"]!["conversation_id"]!.GetValue<string>(), Read<ConversationStatusInput>(request["body"]!));
            case "list_events": return await client.Events.ListAsync(Read<EventsListQuery>(request["query"]!));
            case "log_event": await client.Events.LogAsync(Read<IngestEvent>(request["body"]!)); return null;
            case "log_events": await client.Events.LogBatchAsync(Read<IReadOnlyList<IngestEvent>>(request["body"]!)); return null;
            case "send_message": return await client.Messages.SendAsync(Read<MessageInput>(request["body"]!));
            case "delete_product": await client.Products.DeleteAsync(Read<ProductsDeleteQuery>(request["query"]!)); return null;
            case "get_product": return await client.Products.GetAsync(Read<ProductsGetQuery>(request["query"]!));
            case "search_products": return await client.Products.SearchAsync(Read<ProductsSearchQuery>(request["query"]!));
            case "upsert_product": return await client.Products.UpsertAsync(Read<ProductInput>(request["body"]!));
            case "delete_task": await client.Tasks.DeleteAsync(Read<TasksDeleteQuery>(request["query"]!)); return null;
            case "get_task": return await client.Tasks.GetAsync(Read<TasksGetQuery>(request["query"]!));
            case "list_tasks": return await client.Tasks.ListAsync(Read<TasksListQuery>(request["query"]!));
            case "upsert_task": return await client.Tasks.UpsertAsync(Read<TaskInput>(request["body"]!));
            default: throw new InvalidOperationException();
        }
    }
}
