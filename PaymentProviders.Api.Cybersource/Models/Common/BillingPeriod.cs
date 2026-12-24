using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingPeriod
{
    [JsonProperty("length")]
    public string? Length { get; set; }

    [JsonProperty("unit")]
    public string? Unit { get; set; }
}
