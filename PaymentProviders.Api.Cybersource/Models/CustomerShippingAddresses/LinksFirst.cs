using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class LinksFirst
{
    [JsonProperty("href")]
    public string? Href { get; set; }
}
