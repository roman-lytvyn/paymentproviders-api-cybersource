using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsDeRegistrationBuyerInformation
{
    [JsonProperty("dateOfBirth")]
    public string? DateOfBirth { get; set; }

    [JsonProperty("gender")]
    public string? Gender { get; set; }

    [JsonProperty("language")]
    public string? Language { get; set; }
}
