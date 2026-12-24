using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class UpdatePlanProcessingInformation
{
    [JsonProperty("subscriptionBillingOptions")]
    public SubscriptionBillingOptions? SubscriptionBillingOptions { get; set; }
}
