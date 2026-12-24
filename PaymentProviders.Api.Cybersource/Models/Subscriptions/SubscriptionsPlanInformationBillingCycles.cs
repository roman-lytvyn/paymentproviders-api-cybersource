using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SubscriptionsPlanInformationBillingCycles
{
    [JsonProperty("total")]
    public string? Total { get; set; }

    [JsonProperty("current")]
    public string? Current { get; set; }
}
