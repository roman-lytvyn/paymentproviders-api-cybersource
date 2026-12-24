using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillTo
{
    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    [JsonProperty("lastName")]
    public string? LastName { get; set; }

    [JsonProperty("middleName")]
    public string? MiddleName { get; set; }

    [JsonProperty("nameSuffix")]
    public string? NameSuffix { get; set; }

    [JsonProperty("title")]
    public string? Title { get; set; }

    [JsonProperty("company")]
    public Company? Company { get; set; }

    [JsonProperty("address1")]
    public string? Address1 { get; set; }

    [JsonProperty("address2")]
    public string? Address2 { get; set; }

    [JsonProperty("address3")]
    public string? Address3 { get; set; }

    [JsonProperty("address4")]
    public string? Address4 { get; set; }

    [JsonProperty("locality")]
    public string? Locality { get; set; }

    [JsonProperty("administrativeArea")]
    public string? AdministrativeArea { get; set; }

    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }

    [JsonProperty("county")]
    public string? County { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("district")]
    public string? District { get; set; }

    [JsonProperty("buildingNumber")]
    public string? BuildingNumber { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("emailDomain")]
    public string? EmailDomain { get; set; }

    [JsonProperty("phoneNumber")]
    public string? PhoneNumber { get; set; }

    [JsonProperty("phoneType")]
    public string? PhoneType { get; set; }

    [JsonProperty("verificationStatus")]
    public string? VerificationStatus { get; set; }

    [JsonProperty("alternatePhoneNumber")]
    public string? AlternatePhoneNumber { get; set; }

    [JsonProperty("alternateEmail")]
    public string? AlternateEmail { get; set; }
}
