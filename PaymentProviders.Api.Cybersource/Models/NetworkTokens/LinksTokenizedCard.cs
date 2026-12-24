using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class LinksTokenizedCard
{
    [JsonProperty("href")]
    public string? Href { get; set; }
}
