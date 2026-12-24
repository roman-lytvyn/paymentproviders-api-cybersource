using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePushFundsTransferPaymentInformation
{
    [JsonProperty("card")]
    public CreatePushFundsTransferPaymentInformationCard? Card { get; set; }

    [JsonProperty("customer")]
    public CreatePushFundsTransferPaymentInformationCustomer? Customer { get; set; }

    [JsonProperty("paymentInstrument")]
    public PaymentInformationPaymentInstrument? PaymentInstrument { get; set; }

    [JsonProperty("instrumentIdentifier")]
    public CreatePushFundsTransferPaymentInformationInstrumentIdentifier? InstrumentIdentifier { get; set; }
}
