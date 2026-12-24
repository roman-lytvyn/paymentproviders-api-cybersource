using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCaseRecipientInformation
{
    [JsonProperty("email")]
    public string? Email { get; set; }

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

    [JsonProperty("phoneNumber")]
    public string? PhoneNumber { get; set; }

    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }

    [JsonProperty("accountId")]
    public string? AccountId { get; set; }

    [JsonProperty("accountType")]
    public string? AccountType { get; set; }

    [JsonProperty("nationality")]
    public string? Nationality { get; set; }

    [JsonProperty("countryOfBirth")]
    public string? CountryOfBirth { get; set; }

    [JsonProperty("occupation")]
    public string? Occupation { get; set; }

    [JsonProperty("minorCountrySubdivisionCode")]
    public string? MinorCountrySubdivisionCode { get; set; }

    [JsonProperty("majorCountrySubdivisionCode")]
    public string? MajorCountrySubdivisionCode { get; set; }
}
