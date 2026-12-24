using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultProcessorInformation
{
    [JsonProperty("processor")]
    public Processor? Processor { get; set; }

    [JsonProperty("multiProcessorRouting")]
    public List<MultiProcessorRouting>? MultiProcessorRouting { get; set; }

    [JsonProperty("transactionId")]
    public string? TransactionId { get; set; }

    [JsonProperty("networkTransactionId")]
    public string? NetworkTransactionId { get; set; }

    [JsonProperty("retrievalReferenceNumber")]
    public string? RetrievalReferenceNumber { get; set; }

    [JsonProperty("responseId")]
    public string? ResponseId { get; set; }

    [JsonProperty("approvalCode")]
    public string? ApprovalCode { get; set; }

    [JsonProperty("responseCode")]
    public string? ResponseCode { get; set; }

    [JsonProperty("avs")]
    public Avs? Avs { get; set; }

    [JsonProperty("cardVerification")]
    public CreateBundledDecisionManagerCaseProcessorInformationCardVerification? CardVerification { get; set; }

    [JsonProperty("achVerification")]
    public AchVerification? AchVerification { get; set; }

    [JsonProperty("electronicVerificationResults")]
    public GetTransactionResultProcessorInformationElectronicVerificationResults? ElectronicVerificationResults { get; set; }

    [JsonProperty("issuerInformation")]
    public RefreshPaymentStatusResultIssuerInformation? IssuerInformation { get; set; }

    [JsonProperty("eventStatus")]
    public string? EventStatus { get; set; }

    [JsonProperty("systemTraceAuditNumber")]
    public string? SystemTraceAuditNumber { get; set; }

    [JsonProperty("responseCodeSource")]
    public string? ResponseCodeSource { get; set; }

    [JsonProperty("paymentAccountReferenceNumber")]
    public string? PaymentAccountReferenceNumber { get; set; }

    [JsonProperty("responseDetails")]
    public string? ResponseDetails { get; set; }

    [JsonProperty("rawResponseLocal")]
    public string? RawResponseLocal { get; set; }

    [JsonProperty("rawResponse")]
    public string? RawResponse { get; set; }

    [JsonProperty("routing")]
    public Routing? Routing { get; set; }
}
