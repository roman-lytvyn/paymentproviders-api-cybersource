using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsDeRegistrationResultPaymentInformationBank
{
    [JsonProperty("iban")]
    public string? Iban { get; set; }
}
