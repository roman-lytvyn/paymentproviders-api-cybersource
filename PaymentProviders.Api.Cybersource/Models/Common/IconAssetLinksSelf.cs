using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class IconAssetLinksSelf
{
    [JsonProperty("href")]
    public string? Href { get; set; }
}
