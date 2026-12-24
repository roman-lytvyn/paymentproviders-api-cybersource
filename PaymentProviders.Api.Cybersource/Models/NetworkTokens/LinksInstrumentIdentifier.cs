using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class LinksInstrumentIdentifier
{
    [JsonProperty("href")]
    public string? Href { get; set; }
}
