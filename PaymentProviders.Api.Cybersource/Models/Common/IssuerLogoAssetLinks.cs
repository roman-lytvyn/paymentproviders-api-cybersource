using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class IssuerLogoAssetLinks
{
    [JsonProperty("self")]
    public IssuerLogoAssetLinksSelf? Self { get; set; }
}
