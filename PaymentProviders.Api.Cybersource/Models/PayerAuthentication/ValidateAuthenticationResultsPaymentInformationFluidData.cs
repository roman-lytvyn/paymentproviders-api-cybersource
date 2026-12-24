using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ValidateAuthenticationResultsPaymentInformationFluidData
{
    [JsonProperty("value")]
    public string? Value { get; set; }

    [JsonProperty("keySerialNumber")]
    public string? KeySerialNumber { get; set; }

    [JsonProperty("descriptor")]
    public string? Descriptor { get; set; }

    [JsonProperty("encoding")]
    public string? Encoding { get; set; }
}
