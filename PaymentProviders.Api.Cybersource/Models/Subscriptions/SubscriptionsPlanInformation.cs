using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SubscriptionsPlanInformation
{
    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("billingPeriod")]
    public BillingPeriod? BillingPeriod { get; set; }

    [JsonProperty("billingCycles")]
    public SubscriptionsPlanInformationBillingCycles? BillingCycles { get; set; }
}
