using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class VerificationResults
{
    [JsonProperty("securityCode")]
    public string? SecurityCode { get; set; }

    [JsonProperty("address")]
    public string? Address { get; set; }
}
