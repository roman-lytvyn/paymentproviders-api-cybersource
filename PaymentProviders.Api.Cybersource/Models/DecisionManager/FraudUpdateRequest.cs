using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class FraudUpdateRequest
{
    [JsonProperty("riskInformation")]
    public FraudUpdateRiskInformation? RiskInformation { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public CreateBundledDecisionManagerCaseResultClientReferenceInformation? ClientReferenceInformation { get; set; }
}
