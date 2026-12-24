using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class IncrementAuthResultProcessorInformation
{
    [JsonProperty("approvalCode")]
    public string? ApprovalCode { get; set; }

    [JsonProperty("transactionId")]
    public string? TransactionId { get; set; }

    [JsonProperty("networkTransactionId")]
    public string? NetworkTransactionId { get; set; }

    [JsonProperty("responseCode")]
    public string? ResponseCode { get; set; }

    [JsonProperty("systemTraceAuditNumber")]
    public string? SystemTraceAuditNumber { get; set; }

    [JsonProperty("responseDetails")]
    public string? ResponseDetails { get; set; }

    [JsonProperty("merchantAdvice")]
    public MerchantAdvice? MerchantAdvice { get; set; }

    [JsonProperty("merchantRiskPrediction")]
    public string? MerchantRiskPrediction { get; set; }

    [JsonProperty("sellerProtection")]
    public SellerProtection? SellerProtection { get; set; }

    [JsonProperty("network")]
    public Network? Network { get; set; }
}
