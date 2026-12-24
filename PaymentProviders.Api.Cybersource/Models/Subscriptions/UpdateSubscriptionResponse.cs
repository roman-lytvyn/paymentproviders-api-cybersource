using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class UpdateSubscriptionResponse
{
    [JsonProperty("_links")]
    public SubscriptionsLinks? Links { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("subscriptionInformation")]
    public CreateSubscriptionResultSubscriptionInformation? SubscriptionInformation { get; set; }
}
