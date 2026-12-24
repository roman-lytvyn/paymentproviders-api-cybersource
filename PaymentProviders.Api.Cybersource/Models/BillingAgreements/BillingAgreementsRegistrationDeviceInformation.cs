using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsRegistrationDeviceInformation
{
    [JsonProperty("httpAcceptBrowserValue")]
    public string? HttpAcceptBrowserValue { get; set; }

    [JsonProperty("ipAddress")]
    public string? IpAddress { get; set; }

    [JsonProperty("userAgentBrowserValue")]
    public string? UserAgentBrowserValue { get; set; }
}
