using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BankAccountValidationRequestPaymentInformation
{
    [JsonProperty("customer")]
    public BankAccountValidationRequestPaymentInformationCustomer? Customer { get; set; }

    [JsonProperty("paymentInstrument")]
    public BankAccountValidationRequestPaymentInformationPaymentInstrument? PaymentInstrument { get; set; }

    [JsonProperty("instrumentIdentifier")]
    public BankAccountValidationRequestPaymentInformationInstrumentIdentifier? InstrumentIdentifier { get; set; }

    [JsonProperty("bank")]
    public BankAccountValidationRequestPaymentInformationBank? Bank { get; set; }
}
