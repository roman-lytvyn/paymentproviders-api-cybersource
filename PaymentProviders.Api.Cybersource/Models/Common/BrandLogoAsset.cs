using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BrandLogoAsset
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("_links")]
    public BrandLogoAssetLinks? Links { get; set; }
}
