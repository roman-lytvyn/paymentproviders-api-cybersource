using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePushFundsTransferRecipientInformation
{
    [JsonProperty("paymentInformation")]
    public RecipientInformationPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("address1")]
    public string? Address1 { get; set; }

    [JsonProperty("address2")]
    public string? Address2 { get; set; }

    [JsonProperty("locality")]
    public string? Locality { get; set; }

    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }

    [JsonProperty("administrativeArea")]
    public string? AdministrativeArea { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    [JsonProperty("middleName")]
    public string? MiddleName { get; set; }

    [JsonProperty("lastName")]
    public string? LastName { get; set; }

    [JsonProperty("phoneNumber")]
    public string? PhoneNumber { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("personalIdentification")]
    public RecipientInformationPersonalIdentification? PersonalIdentification { get; set; }

    [JsonProperty("buildingNumber")]
    public string? BuildingNumber { get; set; }

    [JsonProperty("streetName")]
    public string? StreetName { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }
}
