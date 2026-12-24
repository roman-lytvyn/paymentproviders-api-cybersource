using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PostTokenPaymentCredentialsV3ResultLinks
{
    [JsonProperty("customer")]
    public PostTokenPaymentCredentialsV3ResultLinksCustomer? Customer { get; set; }

    [JsonProperty("paymentInstruments")]
    public PostTokenPaymentCredentialsV3ResultLinksPaymentInstruments? PaymentInstruments { get; set; }

    [JsonProperty("instrumentIdentifier")]
    public LinksInstrumentIdentifier? InstrumentIdentifier { get; set; }

    [JsonProperty("tokenizedCard")]
    public LinksTokenizedCard? TokenizedCard { get; set; }
}
