using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ElectronicVerificationResults
{
    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("codeRaw")]
    public string? CodeRaw { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("emailRaw")]
    public string? EmailRaw { get; set; }

    [JsonProperty("phoneNumber")]
    public string? PhoneNumber { get; set; }

    [JsonProperty("phoneNumberRaw")]
    public string? PhoneNumberRaw { get; set; }

    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }

    [JsonProperty("postalCodeRaw")]
    public string? PostalCodeRaw { get; set; }

    [JsonProperty("street")]
    public string? Street { get; set; }

    [JsonProperty("streetRaw")]
    public string? StreetRaw { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("nameRaw")]
    public string? NameRaw { get; set; }

    [JsonProperty("firstNameRaw")]
    public string? FirstNameRaw { get; set; }

    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    [JsonProperty("middleNameRaw")]
    public string? MiddleNameRaw { get; set; }

    [JsonProperty("middleName")]
    public string? MiddleName { get; set; }

    [JsonProperty("lastNameRaw")]
    public string? LastNameRaw { get; set; }

    [JsonProperty("lastName")]
    public string? LastName { get; set; }
}
