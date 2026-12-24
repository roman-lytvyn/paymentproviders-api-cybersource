using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AddNegativeDeviceInformation
{
    [JsonProperty("ipAddress")]
    public string? IpAddress { get; set; }

    [JsonProperty("networkIpAddress")]
    public string? NetworkIpAddress { get; set; }
}
