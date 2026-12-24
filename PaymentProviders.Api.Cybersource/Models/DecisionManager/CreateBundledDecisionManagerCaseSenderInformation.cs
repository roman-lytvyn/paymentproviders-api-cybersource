using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCaseSenderInformation
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    [JsonProperty("middleName")]
    public string? MiddleName { get; set; }

    [JsonProperty("lastName")]
    public string? LastName { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }

    [JsonProperty("administrativeArea")]
    public string? AdministrativeArea { get; set; }

    [JsonProperty("address1")]
    public string? Address1 { get; set; }

    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }

    [JsonProperty("locality")]
    public string? Locality { get; set; }

    [JsonProperty("referenceNumber")]
    public string? ReferenceNumber { get; set; }

    [JsonProperty("phoneNumber")]
    public string? PhoneNumber { get; set; }

    [JsonProperty("dateOfBirth")]
    public string? DateOfBirth { get; set; }

    [JsonProperty("vatRegistrationNumber")]
    public string? VatRegistrationNumber { get; set; }

    [JsonProperty("personalIdType")]
    public string? PersonalIdType { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("identificationNumber")]
    public string? IdentificationNumber { get; set; }

    [JsonProperty("account")]
    public CreateBundledDecisionManagerCaseSenderInformationAccount? Account { get; set; }
}
