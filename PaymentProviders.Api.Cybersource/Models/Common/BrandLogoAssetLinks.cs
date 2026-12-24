using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BrandLogoAssetLinks
{
    [JsonProperty("self")]
    public BrandLogoAssetLinksSelf? Self { get; set; }
}
