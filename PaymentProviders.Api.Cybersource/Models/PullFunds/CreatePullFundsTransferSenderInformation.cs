using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsTransferSenderInformation
{
    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }

    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    [JsonProperty("middleInitial")]
    public string? MiddleInitial { get; set; }

    [JsonProperty("middleName")]
    public string? MiddleName { get; set; }

    [JsonProperty("lastName")]
    public string? LastName { get; set; }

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

    [JsonProperty("paymentInformation")]
    public CreatePullFundsTransferSenderInformationPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("consumerAuthentication")]
    public ApiConsumerAuthentication? ConsumerAuthentication { get; set; }

    [JsonProperty("personalIdentification")]
    public CreatePullFundsTransferSenderInformationPersonalIdentification? PersonalIdentification { get; set; }

    [JsonProperty("referenceNumber")]
    public string? ReferenceNumber { get; set; }

    [JsonProperty("account")]
    public CreatePullFundsTransferSenderInformationAccount? Account { get; set; }

    [JsonProperty("aliasName")]
    public string? AliasName { get; set; }

    [JsonProperty("countryOfBirth")]
    public string? CountryOfBirth { get; set; }

    [JsonProperty("dateOfBirth")]
    public string? DateOfBirth { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("nationality")]
    public string? Nationality { get; set; }

    [JsonProperty("occupation")]
    public string? Occupation { get; set; }

    [JsonProperty("phoneNumber")]
    public string? PhoneNumber { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }
}
