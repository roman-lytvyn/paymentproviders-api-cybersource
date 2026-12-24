using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSubscriptionResponse
{
    [JsonProperty("_links")]
    public CreateSubscriptionResultLinks? Links { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("subscriptionInformation")]
    public CreateSubscriptionResultSubscriptionInformation? SubscriptionInformation { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public SubscriptionsClientReferenceInformation? ClientReferenceInformation { get; set; }
}
