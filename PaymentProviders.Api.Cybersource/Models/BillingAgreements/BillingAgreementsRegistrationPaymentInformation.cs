using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsRegistrationPaymentInformation
{
    [JsonProperty("card")]
    public BillingAgreementsRegistrationPaymentInformationCard? Card { get; set; }

    [JsonProperty("tokenizedCard")]
    public PaymentInformationTokenizedCard? TokenizedCard { get; set; }

    [JsonProperty("paymentType")]
    public BillingAgreementsRegistrationPaymentInformationPaymentType? PaymentType { get; set; }

    [JsonProperty("bank")]
    public BillingAgreementsRegistrationPaymentInformationBank? Bank { get; set; }
}
