using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsRegistrationResultLinks
{
    [JsonProperty("self")]
    public Self? Self { get; set; }

    [JsonProperty("updateAgreement")]
    public Self? UpdateAgreement { get; set; }

    [JsonProperty("revokeAgreement")]
    public Self? RevokeAgreement { get; set; }

    [JsonProperty("status")]
    public Self? Status { get; set; }
}
