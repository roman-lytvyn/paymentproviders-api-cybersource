using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class InstrumentIdentifierLinksSelf
{
    [JsonProperty("href")]
    public string? Href { get; set; }
}
