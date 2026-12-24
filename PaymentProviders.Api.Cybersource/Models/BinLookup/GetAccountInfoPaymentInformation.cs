using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetAccountInfoPaymentInformation
{
    [JsonProperty("card")]
    public GetAccountInfoPaymentInformationCard? Card { get; set; }

    [JsonProperty("customer")]
    public SubscriptionsPaymentInformationCustomer? Customer { get; set; }

    [JsonProperty("paymentInstrument")]
    public PaymentInstrument? PaymentInstrument { get; set; }

    [JsonProperty("instrumentIdentifier")]
    public InstrumentIdentifier? InstrumentIdentifier { get; set; }
}
