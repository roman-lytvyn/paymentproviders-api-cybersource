using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BrandLogoAssetLinksSelf
{
    [JsonProperty("href")]
    public string? Href { get; set; }
}
