using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsRegistrationResultInstallmentInformation
{
    [JsonProperty("identifier")]
    public string? Identifier { get; set; }
}
