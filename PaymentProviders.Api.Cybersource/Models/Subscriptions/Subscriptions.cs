using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Subscriptions
{
    [JsonProperty("_links")]
    public SubscriptionsLinks? Links { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("planInformation")]
    public SubscriptionsPlanInformation? PlanInformation { get; set; }

    [JsonProperty("subscriptionInformation")]
    public SubscriptionInformation? SubscriptionInformation { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public SubscriptionsClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public SubscriptionsPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("orderInformation")]
    public SubscriptionsOrderInformation? OrderInformation { get; set; }
}
