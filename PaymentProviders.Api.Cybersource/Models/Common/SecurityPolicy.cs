using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SecurityPolicy
{
    [JsonProperty("securityType")]
    public string? SecurityType { get; set; }

    [JsonProperty("config")]
    public Config? Config { get; set; }
}
