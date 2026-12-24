using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class LinksLast
{
    [JsonProperty("href")]
    public string? Href { get; set; }
}
