using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class HostedPaymentInformation
{
    [JsonProperty("hostName")]
    public string? HostName { get; set; }

    [JsonProperty("ipAddress")]
    public string? IpAddress { get; set; }

    [JsonProperty("userAgent")]
    public UserAgent? UserAgent { get; set; }
}
