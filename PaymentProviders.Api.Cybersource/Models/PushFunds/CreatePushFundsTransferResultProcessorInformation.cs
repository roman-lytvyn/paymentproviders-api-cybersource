using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePushFundsTransferResultProcessorInformation
{
    [JsonProperty("transactionId")]
    public long? TransactionId { get; set; }

    [JsonProperty("responseCode")]
    public string? ResponseCode { get; set; }

    [JsonProperty("systemTraceAuditNumber")]
    public string? SystemTraceAuditNumber { get; set; }

    [JsonProperty("retrievalReferenceNumber")]
    public string? RetrievalReferenceNumber { get; set; }

    [JsonProperty("actionCode")]
    public string? ActionCode { get; set; }

    [JsonProperty("approvalCode")]
    public string? ApprovalCode { get; set; }

    [JsonProperty("feeProgramIndicator")]
    public string? FeeProgramIndicator { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("routing")]
    public ProcessorInformationRouting? Routing { get; set; }

    [JsonProperty("settlement")]
    public Settlement? Settlement { get; set; }

    [JsonProperty("merchantAdvice")]
    public CreatePushFundsTransferResultProcessorInformationMerchantAdvice? MerchantAdvice { get; set; }

    [JsonProperty("avs")]
    public OctCreatePaymentResultProcessorInformationAvs? Avs { get; set; }

    [JsonProperty("customer")]
    public OctCreatePaymentResultProcessorInformationCustomer? Customer { get; set; }

    [JsonProperty("electronicVerificationResults")]
    public ProcessorInformationElectronicVerificationResults? ElectronicVerificationResults { get; set; }

    [JsonProperty("cardVerification")]
    public ProcessorInformationCardVerification? CardVerification { get; set; }
}
