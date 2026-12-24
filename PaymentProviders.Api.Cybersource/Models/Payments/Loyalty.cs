using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Loyalty
{
    [JsonProperty("accountNumber")]
    public string? AccountNumber { get; set; }

    [JsonProperty("level")]
    public string? Level { get; set; }
}
