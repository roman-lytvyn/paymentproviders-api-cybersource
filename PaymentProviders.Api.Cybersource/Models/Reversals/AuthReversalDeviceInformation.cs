using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AuthReversalDeviceInformation
{
    [JsonProperty("deviceType")]
    public string? DeviceType { get; set; }
}
