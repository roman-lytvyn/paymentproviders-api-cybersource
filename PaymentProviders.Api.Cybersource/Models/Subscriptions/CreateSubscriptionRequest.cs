using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSubscriptionRequest
{
    [JsonProperty("clientReferenceInformation")]
    public SubscriptionsClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("processingInformation")]
    public CreateSubscriptionProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("planInformation")]
    public CreateSubscriptionPlanInformation? PlanInformation { get; set; }

    [JsonProperty("subscriptionInformation")]
    public CreateSubscriptionSubscriptionInformation? SubscriptionInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public CreateSubscriptionPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("orderInformation")]
    public CreateSubscriptionOrderInformation? OrderInformation { get; set; }
}
