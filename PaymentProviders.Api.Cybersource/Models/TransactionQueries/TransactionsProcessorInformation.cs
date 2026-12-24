using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionsProcessorInformation
{
    [JsonProperty("rejectReasonCode")]
    public string? RejectReasonCode { get; set; }

    [JsonProperty("rejectReasonText")]
    public string? RejectReasonText { get; set; }

    [JsonProperty("approvalCode")]
    public string? ApprovalCode { get; set; }

    [JsonProperty("cardVerification")]
    public TransactionsProcessorInformationCardVerification? CardVerification { get; set; }

    [JsonProperty("consumerAuthenticationResponse")]
    public TransactionsProcessorInformationConsumerAuthenticationResponse? ConsumerAuthenticationResponse { get; set; }

    [JsonProperty("feeProgramDescription")]
    public string? FeeProgramDescription { get; set; }

    [JsonProperty("feeProgramId")]
    public string? FeeProgramId { get; set; }

    [JsonProperty("network")]
    public string? Network { get; set; }

    [JsonProperty("processingDate")]
    public string? ProcessingDate { get; set; }

    [JsonProperty("processor")]
    public string? Processor { get; set; }

    [JsonProperty("reasonCodeDetails")]
    public string? ReasonCodeDetails { get; set; }

    [JsonProperty("reasonCodeValue")]
    public string? ReasonCodeValue { get; set; }

    [JsonProperty("responseCode")]
    public string? ResponseCode { get; set; }

    [JsonProperty("responseDetails")]
    public string? ResponseDetails { get; set; }

    [JsonProperty("responseDetailsOriginal")]
    public string? ResponseDetailsOriginal { get; set; }

    [JsonProperty("retrievalReferenceNumber")]
    public string? RetrievalReferenceNumber { get; set; }

    [JsonProperty("settlementDateTime")]
    public string? SettlementDateTime { get; set; }

    [JsonProperty("statusCode")]
    public string? StatusCode { get; set; }

    [JsonProperty("systemTraceAuditNumber")]
    public string? SystemTraceAuditNumber { get; set; }

    [JsonProperty("transactionDateTime")]
    public string? TransactionDateTime { get; set; }

    [JsonProperty("transactionId")]
    public string? TransactionId { get; set; }

    [JsonProperty("transactionType")]
    public string? TransactionType { get; set; }
}
