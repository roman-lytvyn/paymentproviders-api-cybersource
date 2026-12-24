using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OctCreatePaymentResultProcessorInformation
{
    [JsonProperty("approvalCode")]
    public string? ApprovalCode { get; set; }

    [JsonProperty("responseCode")]
    public string? ResponseCode { get; set; }

    [JsonProperty("transactionId")]
    public string? TransactionId { get; set; }

    [JsonProperty("systemTraceAuditNumber")]
    public string? SystemTraceAuditNumber { get; set; }

    [JsonProperty("responseCodeSource")]
    public string? ResponseCodeSource { get; set; }

    [JsonProperty("merchantAdvice")]
    public ProcessorInformationMerchantAdvice? MerchantAdvice { get; set; }

    [JsonProperty("avs")]
    public OctCreatePaymentResultProcessorInformationAvs? Avs { get; set; }

    [JsonProperty("customer")]
    public OctCreatePaymentResultProcessorInformationCustomer? Customer { get; set; }

    [JsonProperty("electronicVerificationResults")]
    public ProcessorInformationElectronicVerificationResults? ElectronicVerificationResults { get; set; }

    [JsonProperty("cardVerification")]
    public ProcessorInformationCardVerification? CardVerification { get; set; }
}
