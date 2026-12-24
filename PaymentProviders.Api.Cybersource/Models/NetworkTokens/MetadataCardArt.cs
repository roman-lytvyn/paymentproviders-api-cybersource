using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class MetadataCardArt
{
    [JsonProperty("combinedAsset")]
    public CardArtCombinedAsset? CombinedAsset { get; set; }
}
