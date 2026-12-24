using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CustomerAccountPreviousLogin
{
    [JsonProperty("date")]
    public string? Date { get; set; }

    [JsonProperty("deviceId")]
    public string? DeviceId { get; set; }

    [JsonProperty("deviceType")]
    public string? DeviceType { get; set; }

    [JsonProperty("ipAddress")]
    public PreviousLoginIpAddress? IpAddress { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }
}
