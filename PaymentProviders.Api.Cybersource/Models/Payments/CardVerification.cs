using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CardVerification
{
    [JsonProperty("checkAVS")]
    public string? CheckAVS { get; set; }

    [JsonProperty("checkANI")]
    public string? CheckANI { get; set; }
}
