using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CombinedAsset
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("_links")]
    public CombinedAssetLinks? Links { get; set; }
}
