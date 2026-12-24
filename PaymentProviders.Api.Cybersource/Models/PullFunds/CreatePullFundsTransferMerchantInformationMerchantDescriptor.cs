using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsTransferMerchantInformationMerchantDescriptor
{
    [JsonProperty("address1")]
    public string? Address1 { get; set; }

    [JsonProperty("administrativeArea")]
    public string? AdministrativeArea { get; set; }

    [JsonProperty("contact")]
    public string? Contact { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("county")]
    public string? County { get; set; }

    [JsonProperty("customerServicePhoneNumber")]
    public string? CustomerServicePhoneNumber { get; set; }

    [JsonProperty("locality")]
    public string? Locality { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("phone")]
    public string? Phone { get; set; }

    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }
}
