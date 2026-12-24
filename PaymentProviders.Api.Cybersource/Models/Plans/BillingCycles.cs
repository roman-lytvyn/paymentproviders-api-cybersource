using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingCycles
{
    [JsonProperty("total")]
    public string? Total { get; set; }
}
