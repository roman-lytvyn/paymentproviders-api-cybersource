using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class DefaultPaymentInstrumentLinksSelf
{
    [JsonProperty("href")]
    public string? Href { get; set; }
}
