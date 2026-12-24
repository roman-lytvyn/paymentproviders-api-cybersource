using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class FraudUpdateRiskInformation
{
    [JsonProperty("markingDetails")]
    public RiskInformationMarkingDetails? MarkingDetails { get; set; }
}
