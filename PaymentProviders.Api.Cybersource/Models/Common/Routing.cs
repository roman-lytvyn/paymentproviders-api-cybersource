using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Routing
{
    [JsonProperty("network")]
    public string? Network { get; set; }

    [JsonProperty("networkName")]
    public string? NetworkName { get; set; }

    [JsonProperty("customerSignatureRequired")]
    public string? CustomerSignatureRequired { get; set; }
}
