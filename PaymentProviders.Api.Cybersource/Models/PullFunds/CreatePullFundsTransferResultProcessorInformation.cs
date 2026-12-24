using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsTransferResultProcessorInformation
{
    [JsonProperty("systemTraceAuditNumber")]
    public string? SystemTraceAuditNumber { get; set; }

    [JsonProperty("approvalCode")]
    public string? ApprovalCode { get; set; }

    [JsonProperty("responseCode")]
    public string? ResponseCode { get; set; }

    [JsonProperty("transactionId")]
    public string? TransactionId { get; set; }

    [JsonProperty("consumerAuthenticationResponse")]
    public ProcessorInformationConsumerAuthenticationResponse? ConsumerAuthenticationResponse { get; set; }

    [JsonProperty("retrievalReferenceNumber")]
    public string? RetrievalReferenceNumber { get; set; }

    [JsonProperty("avs")]
    public OctCreatePaymentResultProcessorInformationAvs? Avs { get; set; }

    [JsonProperty("responseDetails")]
    public string? ResponseDetails { get; set; }

    [JsonProperty("customer")]
    public OctCreatePaymentResultProcessorInformationCustomer? Customer { get; set; }

    [JsonProperty("electronicVerificationResults")]
    public ProcessorInformationElectronicVerificationResults? ElectronicVerificationResults { get; set; }

    [JsonProperty("cardVerification")]
    public ProcessorInformationCardVerification? CardVerification { get; set; }
}
