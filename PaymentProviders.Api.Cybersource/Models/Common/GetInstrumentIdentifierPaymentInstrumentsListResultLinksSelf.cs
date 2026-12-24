using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetInstrumentIdentifierPaymentInstrumentsListResultLinksSelf
{
    [JsonProperty("href")]
    public string? Href { get; set; }
}
