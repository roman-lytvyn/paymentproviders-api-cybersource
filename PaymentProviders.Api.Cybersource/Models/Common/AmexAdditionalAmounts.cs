using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AmexAdditionalAmounts
{
    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("amount")]
    public string? Amount { get; set; }
}
