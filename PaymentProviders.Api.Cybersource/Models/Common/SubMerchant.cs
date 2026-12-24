using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SubMerchant
{
    [JsonProperty("cardAcceptorId")]
    public string? CardAcceptorId { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("address1")]
    public string? Address1 { get; set; }

    [JsonProperty("locality")]
    public string? Locality { get; set; }

    [JsonProperty("administrativeArea")]
    public string? AdministrativeArea { get; set; }

    [JsonProperty("region")]
    public string? Region { get; set; }

    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("phoneNumber")]
    public string? PhoneNumber { get; set; }

    [JsonProperty("merchantCategoryCode")]
    public decimal? MerchantCategoryCode { get; set; }
}
