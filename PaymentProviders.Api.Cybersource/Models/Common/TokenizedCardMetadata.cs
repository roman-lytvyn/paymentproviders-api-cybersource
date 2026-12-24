using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TokenizedCardMetadata
{
    [JsonProperty("cardArt")]
    public CardArt? CardArt { get; set; }

    [JsonProperty("issuer")]
    public Issuer? Issuer { get; set; }

    [JsonProperty("creator")]
    public string? Creator { get; set; }
}
