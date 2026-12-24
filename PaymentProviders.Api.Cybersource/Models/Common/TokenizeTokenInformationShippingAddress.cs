using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TokenizeTokenInformationShippingAddress
{
    [JsonProperty("_links")]
    public DefaultShippingAddressLinks? Links { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("default")]
    public bool? Default { get; set; }

    [JsonProperty("shipTo")]
    public DefaultShippingAddressShipTo? ShipTo { get; set; }

    [JsonProperty("metadata")]
    public DefaultShippingAddressMetadata? Metadata { get; set; }
}
