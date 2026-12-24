using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCaseOrderInformationShipTo
{
    [JsonProperty("address1")]
    public string? Address1 { get; set; }

    [JsonProperty("address2")]
    public string? Address2 { get; set; }

    [JsonProperty("address3")]
    public string? Address3 { get; set; }

    [JsonProperty("administrativeArea")]
    public string? AdministrativeArea { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("destinationTypes")]
    public string? DestinationTypes { get; set; }

    [JsonProperty("locality")]
    public string? Locality { get; set; }

    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    [JsonProperty("lastName")]
    public string? LastName { get; set; }

    [JsonProperty("middleName")]
    public string? MiddleName { get; set; }

    [JsonProperty("phoneNumber")]
    public string? PhoneNumber { get; set; }

    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }

    [JsonProperty("destinationCode")]
    public long? DestinationCode { get; set; }

    [JsonProperty("method")]
    public string? Method { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("company")]
    public string? Company { get; set; }

    [JsonProperty("carrierName")]
    public string? CarrierName { get; set; }
}
