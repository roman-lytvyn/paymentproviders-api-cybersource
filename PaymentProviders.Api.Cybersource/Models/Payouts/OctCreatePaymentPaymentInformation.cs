using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OctCreatePaymentPaymentInformation
{
    [JsonProperty("card")]
    public OctCreatePaymentPaymentInformationCard? Card { get; set; }

    [JsonProperty("customer")]
    public Customer? Customer { get; set; }

    [JsonProperty("paymentInstrument")]
    public PaymentInstrument? PaymentInstrument { get; set; }

    [JsonProperty("instrumentIdentifier")]
    public PaymentInformationInstrumentIdentifier? InstrumentIdentifier { get; set; }

    [JsonProperty("tokenizedCard")]
    public TokenizedCard? TokenizedCard { get; set; }
}
