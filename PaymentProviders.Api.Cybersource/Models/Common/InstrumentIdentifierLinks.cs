using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class InstrumentIdentifierLinks
{
    [JsonProperty("self")]
    public InstrumentIdentifierLinksSelf? Self { get; set; }

    [JsonProperty("paymentInstruments")]
    public LinksPaymentInstruments? PaymentInstruments { get; set; }

    [JsonProperty("tokenized-cards")]
    public TokenizedCards? TokenizedCards { get; set; }
}
