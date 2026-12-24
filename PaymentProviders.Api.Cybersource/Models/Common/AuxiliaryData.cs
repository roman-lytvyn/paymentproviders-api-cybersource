using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AuxiliaryData
{
    [JsonProperty("key")]
    public string? Key { get; set; }

    [JsonProperty("value")]
    public string? Value { get; set; }
}
