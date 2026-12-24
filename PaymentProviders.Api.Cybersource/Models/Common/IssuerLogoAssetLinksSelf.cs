using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class IssuerLogoAssetLinksSelf
{
    [JsonProperty("href")]
    public string? Href { get; set; }
}
