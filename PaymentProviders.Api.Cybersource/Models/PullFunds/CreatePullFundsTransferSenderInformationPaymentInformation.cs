using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsTransferSenderInformationPaymentInformation
{
    [JsonProperty("card")]
    public SenderInformationPaymentInformationCard2? Card { get; set; }

    [JsonProperty("tokenizedCard")]
    public SenderInformationPaymentInformationTokenizedCard? TokenizedCard { get; set; }

    [JsonProperty("customer")]
    public SenderInformationPaymentInformationCustomer? Customer { get; set; }

    [JsonProperty("paymentInstrument")]
    public SenderInformationPaymentInformationPaymentInstrument? PaymentInstrument { get; set; }

    [JsonProperty("instrumentIdentifier")]
    public SenderInformationPaymentInformationInstrumentIdentifier? InstrumentIdentifier { get; set; }

    [JsonProperty("accountType")]
    public string? AccountType { get; set; }
}
