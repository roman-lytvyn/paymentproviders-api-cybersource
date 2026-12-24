using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsDeRegistrationResultLinks
{
    [JsonProperty("self")]
    public Self? Self { get; set; }

    [JsonProperty("status")]
    public Self? Status { get; set; }
}
