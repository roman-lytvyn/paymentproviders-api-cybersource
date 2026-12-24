using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Bonuses
{
    [JsonProperty("month")]
    public string? Month { get; set; }

    [JsonProperty("amount")]
    public string? Amount { get; set; }
}
