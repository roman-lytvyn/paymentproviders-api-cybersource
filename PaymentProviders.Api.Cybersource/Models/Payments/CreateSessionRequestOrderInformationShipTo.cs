using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSessionRequestOrderInformationShipTo
{
    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("title")]
    public string? Title { get; set; }

    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    [JsonProperty("middleName")]
    public string? MiddleName { get; set; }

    [JsonProperty("lastName")]
    public string? LastName { get; set; }

    [JsonProperty("company")]
    public string? Company { get; set; }

    [JsonProperty("address1")]
    public string? Address1 { get; set; }

    [JsonProperty("address2")]
    public string? Address2 { get; set; }

    [JsonProperty("district")]
    public string? District { get; set; }

    [JsonProperty("locality")]
    public string? Locality { get; set; }

    [JsonProperty("administrativeArea")]
    public string? AdministrativeArea { get; set; }

    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("buildingNumber")]
    public string? BuildingNumber { get; set; }

    [JsonProperty("phoneNumber")]
    public string? PhoneNumber { get; set; }

    [JsonProperty("immutable")]
    public string? Immutable { get; set; }

    [JsonProperty("notApplicable")]
    public string? NotApplicable { get; set; }

    [JsonProperty("county")]
    public string? County { get; set; }
}
