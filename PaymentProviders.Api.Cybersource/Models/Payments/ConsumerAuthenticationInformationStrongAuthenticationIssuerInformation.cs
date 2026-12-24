using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ConsumerAuthenticationInformationStrongAuthenticationIssuerInformation
{
    [JsonProperty("riskAnalysisExemptionResult")]
    public string? RiskAnalysisExemptionResult { get; set; }

    [JsonProperty("trustedMerchantExemptionResult")]
    public string? TrustedMerchantExemptionResult { get; set; }

    [JsonProperty("lowValueExemptionResult")]
    public string? LowValueExemptionResult { get; set; }

    [JsonProperty("secureCorporatePaymentResult")]
    public string? SecureCorporatePaymentResult { get; set; }

    [JsonProperty("transactionRiskAnalysisExemptionResult")]
    public string? TransactionRiskAnalysisExemptionResult { get; set; }

    [JsonProperty("delegatedAuthenticationResult")]
    public string? DelegatedAuthenticationResult { get; set; }
}
