using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultProcessorInformationElectronicVerificationResults
{
    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("emailRaw")]
    public string? EmailRaw { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("nameRaw")]
    public string? NameRaw { get; set; }

    [JsonProperty("phoneNumber")]
    public string? PhoneNumber { get; set; }

    [JsonProperty("phoneNumberRaw")]
    public string? PhoneNumberRaw { get; set; }

    [JsonProperty("street")]
    public string? Street { get; set; }

    [JsonProperty("streetRaw")]
    public string? StreetRaw { get; set; }

    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }

    [JsonProperty("postalCodeRaw")]
    public string? PostalCodeRaw { get; set; }
}
