using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSubscriptionPlanInformation
{
    [JsonProperty("billingPeriod")]
    public BillingPeriod? BillingPeriod { get; set; }

    [JsonProperty("billingCycles")]
    public PlanInformationBillingCycles? BillingCycles { get; set; }
}
