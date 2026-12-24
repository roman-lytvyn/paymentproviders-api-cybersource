using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TokenizedCards
{
    [JsonProperty("href")]
    public string? Href { get; set; }
}
