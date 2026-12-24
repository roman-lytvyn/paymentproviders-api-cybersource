using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultConsumerAuthenticationInformationStrongAuthentication
{
    [JsonProperty("lowValueExemptionIndicator")]
    public string? LowValueExemptionIndicator { get; set; }

    [JsonProperty("riskAnalysisExemptionIndicator")]
    public string? RiskAnalysisExemptionIndicator { get; set; }

    [JsonProperty("trustedMerchantExemptionIndicator")]
    public string? TrustedMerchantExemptionIndicator { get; set; }

    [JsonProperty("secureCorporatePaymentIndicator")]
    public string? SecureCorporatePaymentIndicator { get; set; }

    [JsonProperty("delegatedAuthenticationExemptionIndicator")]
    public string? DelegatedAuthenticationExemptionIndicator { get; set; }
}
