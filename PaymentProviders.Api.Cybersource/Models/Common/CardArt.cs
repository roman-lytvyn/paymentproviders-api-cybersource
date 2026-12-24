using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CardArt
{
    [JsonProperty("foregroundColor")]
    public string? ForegroundColor { get; set; }

    [JsonProperty("backgroundColor")]
    public string? BackgroundColor { get; set; }

    [JsonProperty("labelColor")]
    public string? LabelColor { get; set; }

    [JsonProperty("combinedAsset")]
    public CombinedAsset? CombinedAsset { get; set; }

    [JsonProperty("brandLogoAsset")]
    public BrandLogoAsset? BrandLogoAsset { get; set; }

    [JsonProperty("issuerLogoAsset")]
    public IssuerLogoAsset? IssuerLogoAsset { get; set; }

    [JsonProperty("iconAsset")]
    public IconAsset? IconAsset { get; set; }
}
