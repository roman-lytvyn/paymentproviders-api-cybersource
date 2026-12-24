using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ActionDecisionManagerCaseRequest
{
    [JsonProperty("decisionInformation")]
    public DecisionInformation? DecisionInformation { get; set; }

    [JsonProperty("processingInformation")]
    public ActionDecisionManagerCaseProcessingInformation? ProcessingInformation { get; set; }
}
