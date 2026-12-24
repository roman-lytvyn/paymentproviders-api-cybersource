using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ProcessorResults
{
    [JsonProperty("fraudDecision")]
    public string? FraudDecision { get; set; }

    [JsonProperty("fraudDecisionReason")]
    public string? FraudDecisionReason { get; set; }
}
