using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class IconAssetLinks
{
    [JsonProperty("self")]
    public IconAssetLinksSelf? Self { get; set; }
}
