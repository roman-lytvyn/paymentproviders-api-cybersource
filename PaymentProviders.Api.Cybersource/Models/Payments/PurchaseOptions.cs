using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PurchaseOptions
{
    [JsonProperty("isElectronicBenefitsTransfer")]
    public bool? IsElectronicBenefitsTransfer { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("eligibilityIndicator")]
    public string? EligibilityIndicator { get; set; }

    [JsonProperty("benefitAmount")]
    public string? BenefitAmount { get; set; }

    [JsonProperty("benefitType")]
    public string? BenefitType { get; set; }
}
