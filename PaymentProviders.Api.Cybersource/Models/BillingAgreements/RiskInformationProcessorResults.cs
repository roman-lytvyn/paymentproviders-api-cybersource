using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RiskInformationProcessorResults
{
    [JsonProperty("riskScore")]
    public string? RiskScore { get; set; }
}
