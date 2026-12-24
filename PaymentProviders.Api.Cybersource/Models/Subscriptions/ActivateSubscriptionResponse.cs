using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ActivateSubscriptionResponse
{
    [JsonProperty("_links")]
    public IncrementAuthResultLinks? Links { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("subscriptionInformation")]
    public ActivateSubscriptionResultSubscriptionInformation? SubscriptionInformation { get; set; }
}
