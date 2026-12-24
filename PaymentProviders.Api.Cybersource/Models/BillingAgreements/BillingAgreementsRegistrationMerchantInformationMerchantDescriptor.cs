using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsRegistrationMerchantInformationMerchantDescriptor
{
    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }

    [JsonProperty("contact")]
    public string? Contact { get; set; }

    [JsonProperty("locality")]
    public string? Locality { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }
}
