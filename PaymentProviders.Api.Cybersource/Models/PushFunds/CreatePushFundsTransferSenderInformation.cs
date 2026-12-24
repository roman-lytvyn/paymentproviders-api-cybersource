using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePushFundsTransferSenderInformation
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    [JsonProperty("lastName")]
    public string? LastName { get; set; }

    [JsonProperty("middleName")]
    public string? MiddleName { get; set; }

    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }

    [JsonProperty("buildingNumber")]
    public string? BuildingNumber { get; set; }

    [JsonProperty("streetName")]
    public string? StreetName { get; set; }

    [JsonProperty("address1")]
    public string? Address1 { get; set; }

    [JsonProperty("address2")]
    public string? Address2 { get; set; }

    [JsonProperty("locality")]
    public string? Locality { get; set; }

    [JsonProperty("administrativeArea")]
    public string? AdministrativeArea { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("dateOfBirth")]
    public string? DateOfBirth { get; set; }

    [JsonProperty("phoneNumber")]
    public string? PhoneNumber { get; set; }

    [JsonProperty("paymentInformation")]
    public SenderInformationPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("referenceNumber")]
    public string? ReferenceNumber { get; set; }

    [JsonProperty("account")]
    public CreatePushFundsTransferSenderInformationAccount? Account { get; set; }

    [JsonProperty("personalIdentification")]
    public SenderInformationPersonalIdentification? PersonalIdentification { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("vatRegistrationNumber")]
    public string? VatRegistrationNumber { get; set; }
}
