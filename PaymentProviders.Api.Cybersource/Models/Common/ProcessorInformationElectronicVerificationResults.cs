using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ProcessorInformationElectronicVerificationResults
{
    [JsonProperty("emailRaw")]
    public string? EmailRaw { get; set; }

    [JsonProperty("firstNameRaw")]
    public string? FirstNameRaw { get; set; }

    [JsonProperty("lastNameRaw")]
    public string? LastNameRaw { get; set; }

    [JsonProperty("middleNameRaw")]
    public string? MiddleNameRaw { get; set; }

    [JsonProperty("nameRaw")]
    public string? NameRaw { get; set; }

    [JsonProperty("phoneNumberRaw")]
    public string? PhoneNumberRaw { get; set; }
}
