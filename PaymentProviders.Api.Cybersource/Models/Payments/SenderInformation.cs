using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SenderInformation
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

    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }

    [JsonProperty("aliasName")]
    public string? AliasName { get; set; }

    [JsonProperty("referenceNumber")]
    public string? ReferenceNumber { get; set; }

    [JsonProperty("account")]
    public SenderInformationAccount? Account { get; set; }

    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }

    [JsonProperty("taxIdNumber")]
    public decimal? TaxIdNumber { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }
}
