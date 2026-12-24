using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultDeviceInformation
{
    [JsonProperty("ipAddress")]
    public string? IpAddress { get; set; }

    [JsonProperty("hostName")]
    public string? HostName { get; set; }

    [JsonProperty("cookiesAccepted")]
    public string? CookiesAccepted { get; set; }
}
