using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsDeRegistrationResultPaymentInformation
{
    [JsonProperty("eWallet")]
    public BillingAgreementsDeRegistrationResultPaymentInformationEWallet? EWallet { get; set; }

    [JsonProperty("bank")]
    public BillingAgreementsDeRegistrationResultPaymentInformationBank? Bank { get; set; }
}
