using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PlanInformationBillingCycles
{
    [JsonProperty("total")]
    public string? Total { get; set; }
}
