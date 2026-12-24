using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Fingerprint
{
    [JsonProperty("true_ipaddress")]
    public string? TrueIpaddress { get; set; }

    [JsonProperty("hash")]
    public string? Hash { get; set; }

    [JsonProperty("smartId")]
    public string? SmartId { get; set; }
}
