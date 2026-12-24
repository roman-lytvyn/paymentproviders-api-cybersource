using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AmountDetailsTaxDetails
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("amount")]
    public string? Amount { get; set; }

    [JsonProperty("rate")]
    public string? Rate { get; set; }
}
