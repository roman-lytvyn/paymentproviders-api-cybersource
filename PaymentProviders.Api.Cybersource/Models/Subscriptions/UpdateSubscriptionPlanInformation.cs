using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class UpdateSubscriptionPlanInformation
{
    [JsonProperty("billingCycles")]
    public PlanInformationBillingCycles? BillingCycles { get; set; }
}
