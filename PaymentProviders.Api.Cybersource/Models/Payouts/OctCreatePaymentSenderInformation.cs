using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OctCreatePaymentSenderInformation
{
    [JsonProperty("referenceNumber")]
    public string? ReferenceNumber { get; set; }

    [JsonProperty("account")]
    public OctCreatePaymentSenderInformationAccount? Account { get; set; }

    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    [JsonProperty("middleInitial")]
    public string? MiddleInitial { get; set; }

    [JsonProperty("middleName")]
    public string? MiddleName { get; set; }

    [JsonProperty("lastName")]
    public string? LastName { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("address1")]
    public string? Address1 { get; set; }

    [JsonProperty("locality")]
    public string? Locality { get; set; }

    [JsonProperty("administrativeArea")]
    public string? AdministrativeArea { get; set; }

    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }

    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }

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

    [JsonProperty("aliasName")]
    public string? AliasName { get; set; }
}
