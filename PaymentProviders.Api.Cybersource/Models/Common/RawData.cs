using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RawData
{
    [JsonProperty("data")]
    public string? Data { get; set; }

    [JsonProperty("provider")]
    public string? Provider { get; set; }
}
