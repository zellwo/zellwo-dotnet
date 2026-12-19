// Generated from the Zellwo Basic API by generate_csharp.py.
#nullable enable
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Zellwo;

public sealed class AttachmentInput : RequestFields
{
    public required string Base64 { get; init; }
    public string? ContentType { get; init; }
    public required string Name { get; init; }
}

public sealed class CompanyInput : RequestFields
{
    public string? Address { get; init; }
    public string? CompanyCode { get; init; }
    public string? Country { get; init; }
    public string? Email { get; init; }
    public required string ExternalId { get; init; }
    public string? Industry { get; init; }
    public required string Name { get; init; }
    public string? Phone { get; init; }
    private IReadOnlyList<string>? valueTags;
    public IReadOnlyList<string>? Tags { get => valueTags; init { valueTags = value; Mark("tags"); } }
    public string? VatCode { get; init; }
    public string? Website { get; init; }
}

public sealed class CompanyOut
{
    public required string Address { get; init; }
    public required string CompanyCode { get; init; }
    public required string Country { get; init; }
    public required string CreatedAt { get; init; }
    public required string Domain { get; init; }
    public required string Email { get; init; }
    public required string? ExternalId { get; init; }
    public required string Id { get; init; }
    public required string Industry { get; init; }
    public required string Name { get; init; }
    public required string Phone { get; init; }
    public required Dictionary<string, object?> Properties { get; init; }
    public required IReadOnlyList<string> Tags { get; init; }
    public required string VatCode { get; init; }
    public required string Website { get; init; }
}

public sealed class ContactAddedOut
{
    public required bool Added { get; init; }
    public required long MemberCount { get; init; }
}

public sealed class ContactCompanyOut
{
    public required string? ExternalId { get; init; }
    public required string Name { get; init; }
}

public sealed class ContactInput : RequestFields
{
    private string? valueCompanyExternalId;
    public string? CompanyExternalId { get => valueCompanyExternalId; init { valueCompanyExternalId = value; Mark("company_external_id"); } }
    public string? CompanyName { get; init; }
    private string? valueEmail;
    public string? Email { get => valueEmail; init { valueEmail = value; Mark("email"); } }
    public bool? EmailVerified { get; init; }
    private string? valueExternalId;
    public string? ExternalId { get => valueExternalId; init { valueExternalId = value; Mark("external_id"); } }
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    private bool? valueMarketingOptOut;
    public bool? MarketingOptOut { get => valueMarketingOptOut; init { valueMarketingOptOut = value; Mark("marketing_opt_out"); } }
    private string? valuePhone;
    public string? Phone { get => valuePhone; init { valuePhone = value; Mark("phone"); } }
    public bool? PhoneVerified { get; init; }
    private Dictionary<string, object?>? valueProperties;
    public Dictionary<string, object?>? Properties { get => valueProperties; init { valueProperties = value; Mark("properties"); } }
}

public sealed class ContactOut
{
    public required bool Blocked { get; init; }
    public required ContactCompanyOut? Company { get; init; }
    public required long ConversationCount { get; init; }
    public required string CreatedAt { get; init; }
    public required string? CrmStage { get; init; }
    public required string? CrmStatus { get; init; }
    public required string? Email { get; init; }
    public required bool EmailVerified { get; init; }
    public required long EventCount { get; init; }
    public required string? ExternalId { get; init; }
    public required string? FirstName { get; init; }
    public required string Id { get; init; }
    public required Dictionary<string, object?> InitialProperties { get; init; }
    public required bool? IsBusiness { get; init; }
    public required bool IsOnline { get; init; }
    public required string? LastName { get; init; }
    public required bool MarketingOptOut { get; init; }
    public required string? MarketingOptOutAt { get; init; }
    public required string? Phone { get; init; }
    public required bool PhoneVerified { get; init; }
    public required string Profile { get; init; }
    public required Dictionary<string, object?> Properties { get; init; }
}

public sealed class ContactRef : RequestFields
{
    private string? valueEmail;
    public string? Email { get => valueEmail; init { valueEmail = value; Mark("email"); } }
    public bool? EmailVerified { get; init; }
    private string? valueExternalId;
    public string? ExternalId { get => valueExternalId; init { valueExternalId = value; Mark("external_id"); } }
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    private string? valuePhone;
    public string? Phone { get => valuePhone; init { valuePhone = value; Mark("phone"); } }
    public bool? PhoneVerified { get; init; }
}

public sealed class ContactRemovedOut
{
    public required long MemberCount { get; init; }
    public required bool Removed { get; init; }
}

public sealed class ContactSummary
{
    public required string? Email { get; init; }
    public required string? ExternalId { get; init; }
    public required string Name { get; init; }
    public required string? Phone { get; init; }
}

public sealed class ConversationDetailOut
{
    public required string? Category { get; init; }
    public required ContactSummary? Contact { get; init; }
    public required string CreatedAt { get; init; }
    public required string ExternalReference { get; init; }
    public required string Id { get; init; }
    public required IReadOnlyList<MessageOut> Messages { get; init; }
    public required long Number { get; init; }
    public required string? SolvedAt { get; init; }
    public required string? Status { get; init; }
    public required string? Subject { get; init; }
    public required string UpdatedAt { get; init; }
}

public sealed class ConversationOut
{
    public required string? Category { get; init; }
    public required ContactSummary? Contact { get; init; }
    public required string CreatedAt { get; init; }
    public required string ExternalReference { get; init; }
    public required string Id { get; init; }
    public required long Number { get; init; }
    public required string? SolvedAt { get; init; }
    public required string? Status { get; init; }
    public required string? Subject { get; init; }
    public required string UpdatedAt { get; init; }
}

public sealed class ConversationReplyInput : RequestFields
{
    public IReadOnlyList<AttachmentInput>? Attachments { get; init; }
    private string? valueChannel;
    public string? Channel { get => valueChannel; init { valueChannel = value; Mark("channel"); } }
    public required string Content { get; init; }
    public bool? Internal { get; init; }
}

public sealed class ConversationReplyOut
{
    public required string? Channel { get; init; }
    public required MessageOut Message { get; init; }
    public required string? Reason { get; init; }
    public required bool Sent { get; init; }
    public required string? Status { get; init; }
}

public sealed class ConversationStatusInput : RequestFields
{
    public required string Status { get; init; }
}

public sealed class IngestEvent : RequestFields
{
    private string? valueAcceptLanguage;
    public string? AcceptLanguage { get => valueAcceptLanguage; init { valueAcceptLanguage = value; Mark("accept_language"); } }
    private Dictionary<string, object?>? valueAttribution;
    public Dictionary<string, object?>? Attribution { get => valueAttribution; init { valueAttribution = value; Mark("attribution"); } }
    private string? valueCompanyAddress;
    public string? CompanyAddress { get => valueCompanyAddress; init { valueCompanyAddress = value; Mark("company_address"); } }
    private string? valueCompanyCountry;
    public string? CompanyCountry { get => valueCompanyCountry; init { valueCompanyCountry = value; Mark("company_country"); } }
    private string? valueCompanyExternalId;
    public string? CompanyExternalId { get => valueCompanyExternalId; init { valueCompanyExternalId = value; Mark("company_external_id"); } }
    private string? valueCompanyName;
    public string? CompanyName { get => valueCompanyName; init { valueCompanyName = value; Mark("company_name"); } }
    private string? valueCompanyVatCode;
    public string? CompanyVatCode { get => valueCompanyVatCode; init { valueCompanyVatCode = value; Mark("company_vat_code"); } }
    private string? valueCompanyWebsite;
    public string? CompanyWebsite { get => valueCompanyWebsite; init { valueCompanyWebsite = value; Mark("company_website"); } }
    private string? valueEmail;
    public string? Email { get => valueEmail; init { valueEmail = value; Mark("email"); } }
    public bool? EmailVerified { get; init; }
    public required string Event { get; init; }
    private string? valueExternalId;
    public string? ExternalId { get => valueExternalId; init { valueExternalId = value; Mark("external_id"); } }
    private string? valueFirstName;
    public string? FirstName { get => valueFirstName; init { valueFirstName = value; Mark("first_name"); } }
    private string? valueIp;
    public string? Ip { get => valueIp; init { valueIp = value; Mark("ip"); } }
    private bool? valueIsBusiness;
    public bool? IsBusiness { get => valueIsBusiness; init { valueIsBusiness = value; Mark("is_business"); } }
    private string? valueLastName;
    public string? LastName { get => valueLastName; init { valueLastName = value; Mark("last_name"); } }
    public string? Note { get; init; }
    private string? valuePhone;
    public string? Phone { get => valuePhone; init { valuePhone = value; Mark("phone"); } }
    public bool? PhoneVerified { get; init; }
    public Dictionary<string, object?>? Properties { get; init; }
    public string? Referrer { get; init; }
    private string? valueSessionId;
    public string? SessionId { get => valueSessionId; init { valueSessionId = value; Mark("session_id"); } }
    private string? valueSource;
    public string? Source { get => valueSource; init { valueSource = value; Mark("source"); } }
    private long? valueTimestamp;
    public long? Timestamp { get => valueTimestamp; init { valueTimestamp = value; Mark("timestamp"); } }
    public string? Title { get; init; }
    public string? Url { get; init; }
    private string? valueUserAgent;
    public string? UserAgent { get => valueUserAgent; init { valueUserAgent = value; Mark("user_agent"); } }
    [JsonExtensionData] public Dictionary<string, object?> Extra { get; init; } = new();
}

public sealed class ListContactInput : RequestFields
{
    public required ContactRef Contact { get; init; }
}

public sealed class MessageInput : RequestFields
{
    public IReadOnlyList<AttachmentInput>? Attachments { get; init; }
    public required string Body { get; init; }
    private string? valueChannel;
    public string? Channel { get => valueChannel; init { valueChannel = value; Mark("channel"); } }
    public required ContactRef Contact { get; init; }
    private long? valueDepartmentId;
    public long? DepartmentId { get => valueDepartmentId; init { valueDepartmentId = value; Mark("department_id"); } }
    public string? ExternalReference { get; init; }
    private string? valueIdempotencyKey;
    public string? IdempotencyKey { get => valueIdempotencyKey; init { valueIdempotencyKey = value; Mark("idempotency_key"); } }
    public string? Match { get; init; }
    public string? Subject { get; init; }
}

public sealed class MessageOut
{
    public required string Author { get; init; }
    public required string AuthorType { get; init; }
    public required string Channel { get; init; }
    public required string Content { get; init; }
    public required string CreatedAt { get; init; }
    public required string Id { get; init; }
    public required bool Internal { get; init; }
}

public sealed class MessageSentOut
{
    public required string Channel { get; init; }
    public required string ConversationId { get; init; }
    public required bool Created { get; init; }
    public required string MessageId { get; init; }
    public required string? Reason { get; init; }
    public required bool Sent { get; init; }
}

public sealed class PagedConversationOut
{
    public required long Count { get; init; }
    public required IReadOnlyList<ConversationOut> Items { get; init; }
}

public sealed class ProductOut
{
    public required Dictionary<string, object?> Attributes { get; init; }
    public required string Availability { get; init; }
    public required string? AvailabilityDate { get; init; }
    public required string Brand { get; init; }
    public required string Category { get; init; }
    public required string Condition { get; init; }
    public required string Currency { get; init; }
    public required string Description { get; init; }
    public required string ExternalId { get; init; }
    public required string GroupKey { get; init; }
    public required string Gtin { get; init; }
    public required string Id { get; init; }
    public required string? ImageUrl { get; init; }
    public required IReadOnlyList<string> Images { get; init; }
    public required bool IsActive { get; init; }
    public required string Mpn { get; init; }
    public string? Price { get; init; }
    public required string? SalePrice { get; init; }
    public required string? SalePriceUntil { get; init; }
    public required string? Sku { get; init; }
    public required long? StockQuantity { get; init; }
    public required string Title { get; init; }
    public required string Url { get; init; }
}

public sealed class ProductInput : RequestFields
{
    public Dictionary<string, object?>? Attributes { get; init; }
    public string? Availability { get; init; }
    private string? valueAvailabilityDate;
    public string? AvailabilityDate { get => valueAvailabilityDate; init { valueAvailabilityDate = value; Mark("availability_date"); } }
    public string? Brand { get; init; }
    public string? Category { get; init; }
    public string? Condition { get; init; }
    public string? Currency { get; init; }
    public string? Description { get; init; }
    public string? GroupKey { get; init; }
    public string? Gtin { get; init; }
    private string? valueImageUrl;
    public string? ImageUrl { get => valueImageUrl; init { valueImageUrl = value; Mark("image_url"); } }
    public IReadOnlyList<string>? Images { get; init; }
    public bool? IsActive { get; init; }
    public string? Mpn { get; init; }
    private string? valuePrice;
    public string? Price { get => valuePrice; init { valuePrice = value; Mark("price"); } }
    private string? valueSalePrice;
    public string? SalePrice { get => valueSalePrice; init { valueSalePrice = value; Mark("sale_price"); } }
    private string? valueSalePriceUntil;
    public string? SalePriceUntil { get => valueSalePriceUntil; init { valueSalePriceUntil = value; Mark("sale_price_until"); } }
    public required string Sku { get; init; }
    private long? valueStockQuantity;
    public long? StockQuantity { get => valueStockQuantity; init { valueStockQuantity = value; Mark("stock_quantity"); } }
    private string? valueTitle;
    public string? Title { get => valueTitle; init { valueTitle = value; Mark("title"); } }
    public string? Url { get; init; }
}

public sealed class RecordConversationInput : RequestFields
{
    private string? valueCategory;
    public string? Category { get => valueCategory; init { valueCategory = value; Mark("category"); } }
    private long? valueCategoryId;
    public long? CategoryId { get => valueCategoryId; init { valueCategoryId = value; Mark("category_id"); } }
    public required ContactRef Contact { get; init; }
    public string? ExternalReference { get; init; }
    private string? valueIdempotencyKey;
    public string? IdempotencyKey { get => valueIdempotencyKey; init { valueIdempotencyKey = value; Mark("idempotency_key"); } }
    public string? Match { get; init; }
    private RecordedMessageInput? valueMessage;
    public RecordedMessageInput? Message { get => valueMessage; init { valueMessage = value; Mark("message"); } }
    private string? valueStatus;
    public string? Status { get => valueStatus; init { valueStatus = value; Mark("status"); } }
    public string? Subject { get; init; }
}

public sealed class RecordedConversationOut
{
    public required ConversationOut Conversation { get; init; }
    public required bool Created { get; init; }
    public required string? MessageId { get; init; }
}

public sealed class RecordedMessageInput : RequestFields
{
    public IReadOnlyList<AttachmentInput>? Attachments { get; init; }
    public required string Body { get; init; }
    public string? Channel { get; init; }
    public bool? Internal { get; init; }
}

public sealed class CompaniesGetQuery
{
    public string? ExternalId { get; init; }
    public string? Domain { get; init; }
}

public sealed class ContactsDeleteQuery
{
    public string? ExternalId { get; init; }
    public string? Email { get; init; }
    public string? Phone { get; init; }
}

public sealed class ContactsGetQuery
{
    public string? ExternalId { get; init; }
    public string? Email { get; init; }
    public string? Phone { get; init; }
}

public sealed class ContactsRemoveFromListQuery
{
    public string? ExternalId { get; init; }
    public string? Email { get; init; }
    public string? Phone { get; init; }
}

public sealed class ConversationsListQuery
{
    public string? ExternalId { get; init; }
    public string? Email { get; init; }
    public string? Phone { get; init; }
    public string? Status { get; init; }
    public long? Limit { get; init; }
    public long? Offset { get; init; }
}

public sealed class ProductsDeleteQuery
{
    public required string Sku { get; init; }
}

public sealed class ProductsGetQuery
{
    public required string Sku { get; init; }
}

public sealed class CompaniesResource(ZellwoClient client)
{
    public Task<CompanyOut> GetAsync(CompaniesGetQuery? query = null, CancellationToken cancellationToken = default) =>
        client.SendAsync<CompanyOut>(HttpMethod.Get, "/api/v1/companies", query, null, cancellationToken, 200);

    public Task<CompanyOut> UpsertAsync(CompanyInput input, CancellationToken cancellationToken = default) =>
        client.SendAsync<CompanyOut>(HttpMethod.Put, "/api/v1/companies", null, input, cancellationToken, 200, 201);
}

public sealed class ContactsResource(ZellwoClient client)
{
    public Task DeleteAsync(ContactsDeleteQuery? query = null, CancellationToken cancellationToken = default) =>
        client.SendAsync<object?>(HttpMethod.Delete, "/api/v1/contacts", query, null, cancellationToken, 204);

    public Task<ContactOut> GetAsync(ContactsGetQuery? query = null, CancellationToken cancellationToken = default) =>
        client.SendAsync<ContactOut>(HttpMethod.Get, "/api/v1/contacts", query, null, cancellationToken, 200);

    public Task<ContactOut> UpsertAsync(ContactInput input, CancellationToken cancellationToken = default) =>
        client.SendAsync<ContactOut>(HttpMethod.Put, "/api/v1/contacts", null, input, cancellationToken, 200, 201);

    public Task<ContactRemovedOut> RemoveFromListAsync(string listId, ContactsRemoveFromListQuery? query = null, CancellationToken cancellationToken = default) =>
        client.SendAsync<ContactRemovedOut>(HttpMethod.Delete, $"/api/v1/contacts/lists/{Wire.Segment(listId)}", query, null, cancellationToken, 200);

    public Task<ContactAddedOut> AddToListAsync(string listId, ListContactInput input, CancellationToken cancellationToken = default) =>
        client.SendAsync<ContactAddedOut>(HttpMethod.Post, $"/api/v1/contacts/lists/{Wire.Segment(listId)}", null, input, cancellationToken, 200);
}

public sealed class ConversationsResource(ZellwoClient client)
{
    public Task<PagedConversationOut> ListAsync(ConversationsListQuery? query = null, CancellationToken cancellationToken = default) =>
        client.SendAsync<PagedConversationOut>(HttpMethod.Get, "/api/v1/conversations", query, null, cancellationToken, 200);

    public Task<RecordedConversationOut> RecordAsync(RecordConversationInput input, CancellationToken cancellationToken = default) =>
        client.SendAsync<RecordedConversationOut>(HttpMethod.Post, "/api/v1/conversations", null, input, cancellationToken, 200);

    public Task<ConversationDetailOut> GetAsync(string conversationId, CancellationToken cancellationToken = default) =>
        client.SendAsync<ConversationDetailOut>(HttpMethod.Get, $"/api/v1/conversations/{Wire.Segment(conversationId)}", null, null, cancellationToken, 200);

    public Task<ConversationReplyOut> ReplyAsync(string conversationId, ConversationReplyInput input, CancellationToken cancellationToken = default) =>
        client.SendAsync<ConversationReplyOut>(HttpMethod.Post, $"/api/v1/conversations/{Wire.Segment(conversationId)}/messages", null, input, cancellationToken, 200);

    public Task<ConversationOut> SetStatusAsync(string conversationId, ConversationStatusInput input, CancellationToken cancellationToken = default) =>
        client.SendAsync<ConversationOut>(HttpMethod.Post, $"/api/v1/conversations/{Wire.Segment(conversationId)}/status", null, input, cancellationToken, 200);
}

public sealed class EventsResource(ZellwoClient client)
{
    public Task LogAsync(IngestEvent input, CancellationToken cancellationToken = default) =>
        client.SendAsync<object?>(HttpMethod.Post, "/api/v1/events", null, input, cancellationToken, 204);

    public Task LogBatchAsync(IReadOnlyList<IngestEvent> input, CancellationToken cancellationToken = default) =>
        client.SendAsync<object?>(HttpMethod.Post, "/api/v1/events/batch", null, Wire.Batch(input), cancellationToken, 204);
}

public sealed class MessagesResource(ZellwoClient client)
{
    public Task<MessageSentOut> SendAsync(MessageInput input, CancellationToken cancellationToken = default) =>
        client.SendAsync<MessageSentOut>(HttpMethod.Post, "/api/v1/messages", null, input, cancellationToken, 200, 201);
}

public sealed class ProductsResource(ZellwoClient client)
{
    public Task DeleteAsync(ProductsDeleteQuery query, CancellationToken cancellationToken = default) =>
        client.SendAsync<object?>(HttpMethod.Delete, "/api/v1/products", query, null, cancellationToken, 204);

    public Task<ProductOut> GetAsync(ProductsGetQuery query, CancellationToken cancellationToken = default) =>
        client.SendAsync<ProductOut>(HttpMethod.Get, "/api/v1/products", query, null, cancellationToken, 200);

    public Task<ProductOut> UpsertAsync(ProductInput input, CancellationToken cancellationToken = default) =>
        client.SendAsync<ProductOut>(HttpMethod.Put, "/api/v1/products", null, input, cancellationToken, 200, 201);
}
