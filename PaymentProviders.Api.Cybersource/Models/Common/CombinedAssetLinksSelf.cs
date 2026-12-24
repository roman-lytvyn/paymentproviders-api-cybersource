using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CombinedAssetLinksSelf
{
    [JsonProperty("href")]
    public string? Href { get; set; }
}
