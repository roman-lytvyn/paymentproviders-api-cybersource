using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ProcessingInformationPurchaseOptions
{
    [JsonProperty("eligibilityIndicator")]
    public string? EligibilityIndicator { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("benefitAmount")]
    public string? BenefitAmount { get; set; }

    [JsonProperty("benefitType")]
    public string? BenefitType { get; set; }
}
