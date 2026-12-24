using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ValidateExportComplianceDeviceInformation
{
    [JsonProperty("ipAddress")]
    public string? IpAddress { get; set; }

    [JsonProperty("hostName")]
    public string? HostName { get; set; }
}
