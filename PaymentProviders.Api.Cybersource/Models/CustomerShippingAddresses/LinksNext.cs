using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class LinksNext
{
    [JsonProperty("href")]
    public string? Href { get; set; }
}
