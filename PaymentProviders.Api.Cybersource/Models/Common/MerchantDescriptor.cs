using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class MerchantDescriptor
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("alternateName")]
    public string? AlternateName { get; set; }

    [JsonProperty("contact")]
    public string? Contact { get; set; }

    [JsonProperty("address1")]
    public string? Address1 { get; set; }

    [JsonProperty("locality")]
    public string? Locality { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }

    [JsonProperty("administrativeArea")]
    public string? AdministrativeArea { get; set; }

    [JsonProperty("phone")]
    public string? Phone { get; set; }

    [JsonProperty("url")]
    public string? Url { get; set; }

    [JsonProperty("countryOfOrigin")]
    public string? CountryOfOrigin { get; set; }

    [JsonProperty("storeId")]
    public string? StoreId { get; set; }

    [JsonProperty("storeName")]
    public string? StoreName { get; set; }

    [JsonProperty("customerServicePhoneNumber")]
    public string? CustomerServicePhoneNumber { get; set; }
}
