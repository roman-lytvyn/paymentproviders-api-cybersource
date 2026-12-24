using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsRegistrationPaymentInformationPaymentType
{
    [JsonProperty("method")]
    public PaymentInformationPaymentTypeMethod3? Method { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }
}
