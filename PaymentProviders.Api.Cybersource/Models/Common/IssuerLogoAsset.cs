using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class IssuerLogoAsset
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("_links")]
    public IssuerLogoAssetLinks? Links { get; set; }
}
