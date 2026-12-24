using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsRegistrationResultClientReferenceInformation
{
    [JsonProperty("code")]
    public string? Code { get; set; }
}
