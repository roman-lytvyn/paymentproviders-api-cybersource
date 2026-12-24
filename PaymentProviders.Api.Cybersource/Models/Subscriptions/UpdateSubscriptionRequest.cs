using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class UpdateSubscriptionRequest
{
    [JsonProperty("clientReferenceInformation")]
    public SubscriptionsClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("processingInformation")]
    public CreateSubscriptionProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("planInformation")]
    public UpdateSubscriptionPlanInformation? PlanInformation { get; set; }

    [JsonProperty("subscriptionInformation")]
    public UpdateSubscriptionSubscriptionInformation? SubscriptionInformation { get; set; }

    [JsonProperty("orderInformation")]
    public UpdateSubscriptionOrderInformation? OrderInformation { get; set; }
}
