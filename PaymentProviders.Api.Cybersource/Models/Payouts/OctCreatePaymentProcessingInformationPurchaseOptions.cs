using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OctCreatePaymentProcessingInformationPurchaseOptions
{
    [JsonProperty("benefitAmount")]
    public string? BenefitAmount { get; set; }

    [JsonProperty("benefitType")]
    public string? BenefitType { get; set; }
}
