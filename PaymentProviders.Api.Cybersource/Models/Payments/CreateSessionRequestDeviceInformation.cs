using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSessionRequestDeviceInformation
{
    [JsonProperty("ipAddress")]
    public string? IpAddress { get; set; }

    [JsonProperty("deviceType")]
    public string? DeviceType { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("userAgent")]
    public string? UserAgent { get; set; }
}
