using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CombinedAssetLinks
{
    [JsonProperty("self")]
    public CombinedAssetLinksSelf? Self { get; set; }
}
