using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class LinksSelf
{
    [JsonProperty("href")]
    public string? Href { get; set; }
}
