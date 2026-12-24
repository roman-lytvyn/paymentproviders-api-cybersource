using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CardArtCombinedAsset
{
    [JsonProperty("update")]
    public string? Update { get; set; }
}
