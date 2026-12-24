using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TestWebhookSubscriptionResponse
{
    [JsonProperty("eventDate")]
    public string? EventDate { get; set; }

    [JsonProperty("eventType")]
    public string? EventType { get; set; }

    [JsonProperty("organizationId")]
    public string? OrganizationId { get; set; }

    [JsonProperty("payloads")]
    public Payloads? Payloads { get; set; }

    [JsonProperty("productId")]
    public string? ProductId { get; set; }

    [JsonProperty("requestType")]
    public string? RequestType { get; set; }

    [JsonProperty("retryNumber")]
    public long? RetryNumber { get; set; }

    [JsonProperty("transactionTraceId")]
    public string? TransactionTraceId { get; set; }

    [JsonProperty("webhookId")]
    public string? WebhookId { get; set; }
}
