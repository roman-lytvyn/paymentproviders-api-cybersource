using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ValidateAuthenticationResultsDeviceInformation
{
    [JsonProperty("ipAddress")]
    public string? IpAddress { get; set; }
}
