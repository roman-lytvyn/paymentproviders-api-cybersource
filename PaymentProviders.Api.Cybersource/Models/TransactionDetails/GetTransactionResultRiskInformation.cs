using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultRiskInformation
{
    [JsonProperty("profile")]
    public GetTransactionResultRiskInformationProfile? Profile { get; set; }

    [JsonProperty("rules")]
    public List<RiskInformationRules>? Rules { get; set; }

    [JsonProperty("passiveProfile")]
    public GetTransactionResultRiskInformationProfile? PassiveProfile { get; set; }

    [JsonProperty("passiveRules")]
    public List<RiskInformationRules>? PassiveRules { get; set; }

    [JsonProperty("score")]
    public RiskInformationScore? Score { get; set; }

    [JsonProperty("localTime")]
    public string? LocalTime { get; set; }
}
