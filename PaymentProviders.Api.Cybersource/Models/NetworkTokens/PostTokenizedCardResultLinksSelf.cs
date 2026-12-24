using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PostTokenizedCardResultLinksSelf
{
    [JsonProperty("href")]
    public string? Href { get; set; }
}
