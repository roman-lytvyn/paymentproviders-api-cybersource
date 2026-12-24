using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefundPaymentResultProcessorInformation
{
    [JsonProperty("approvalCode")]
    public string? ApprovalCode { get; set; }

    [JsonProperty("transactionId")]
    public string? TransactionId { get; set; }

    [JsonProperty("forwardedAcquirerCode")]
    public string? ForwardedAcquirerCode { get; set; }

    [JsonProperty("merchantNumber")]
    public string? MerchantNumber { get; set; }

    [JsonProperty("responseCode")]
    public string? ResponseCode { get; set; }

    [JsonProperty("responseSourceCode")]
    public string? ResponseSourceCode { get; set; }

    [JsonProperty("achVerification")]
    public AchVerification? AchVerification { get; set; }

    [JsonProperty("networkTransactionId")]
    public string? NetworkTransactionId { get; set; }

    [JsonProperty("settlementDate")]
    public string? SettlementDate { get; set; }

    [JsonProperty("updateTimeUtc")]
    public string? UpdateTimeUtc { get; set; }

    [JsonProperty("network")]
    public Network? Network { get; set; }

    [JsonProperty("merchantAdvice")]
    public ProcessorInformationMerchantAdvice? MerchantAdvice { get; set; }

    [JsonProperty("transactionLinkIdentifier")]
    public string? TransactionLinkIdentifier { get; set; }
}
