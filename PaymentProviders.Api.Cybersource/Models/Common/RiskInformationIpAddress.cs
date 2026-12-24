using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RiskInformationIpAddress
{
    [JsonProperty("anonymizerStatus")]
    public string? AnonymizerStatus { get; set; }

    [JsonProperty("locality")]
    public string? Locality { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("administrativeArea")]
    public string? AdministrativeArea { get; set; }

    [JsonProperty("routingMethod")]
    public string? RoutingMethod { get; set; }

    [JsonProperty("carrier")]
    public string? Carrier { get; set; }

    [JsonProperty("organization")]
    public string? Organization { get; set; }
}
