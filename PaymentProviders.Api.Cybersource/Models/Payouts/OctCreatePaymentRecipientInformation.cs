using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OctCreatePaymentRecipientInformation
{
    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    [JsonProperty("middleName")]
    public string? MiddleName { get; set; }

    [JsonProperty("lastName")]
    public string? LastName { get; set; }

    [JsonProperty("address1")]
    public string? Address1 { get; set; }

    [JsonProperty("locality")]
    public string? Locality { get; set; }

    [JsonProperty("administrativeArea")]
    public string? AdministrativeArea { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }

    [JsonProperty("phoneNumber")]
    public string? PhoneNumber { get; set; }

    [JsonProperty("aliasName")]
    public string? AliasName { get; set; }

    [JsonProperty("nationality")]
    public string? Nationality { get; set; }

    [JsonProperty("countryOfBirth")]
    public string? CountryOfBirth { get; set; }

    [JsonProperty("occupation")]
    public string? Occupation { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }
}
