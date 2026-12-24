using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePaymentResultProcessorInformation
{
    [JsonProperty("authIndicator")]
    public string? AuthIndicator { get; set; }

    [JsonProperty("approvalCode")]
    public string? ApprovalCode { get; set; }

    [JsonProperty("cardReferenceData")]
    public string? CardReferenceData { get; set; }

    [JsonProperty("transactionId")]
    public string? TransactionId { get; set; }

    [JsonProperty("networkTransactionId")]
    public string? NetworkTransactionId { get; set; }

    [JsonProperty("responseCode")]
    public string? ResponseCode { get; set; }

    [JsonProperty("responseCodeSource")]
    public string? ResponseCodeSource { get; set; }

    [JsonProperty("responseDetails")]
    public string? ResponseDetails { get; set; }

    [JsonProperty("responseCategoryCode")]
    public string? ResponseCategoryCode { get; set; }

    [JsonProperty("responseSourceCode")]
    public string? ResponseSourceCode { get; set; }

    [JsonProperty("forwardedAcquirerCode")]
    public string? ForwardedAcquirerCode { get; set; }

    [JsonProperty("settlementDate")]
    public string? SettlementDate { get; set; }

    [JsonProperty("sequenceNumber")]
    public string? SequenceNumber { get; set; }

    [JsonProperty("avs")]
    public Avs? Avs { get; set; }

    [JsonProperty("cardVerification")]
    public ProcessorInformationCardVerification? CardVerification { get; set; }

    [JsonProperty("merchantAdvice")]
    public MerchantAdvice? MerchantAdvice { get; set; }

    [JsonProperty("electronicVerificationResults")]
    public ElectronicVerificationResults? ElectronicVerificationResults { get; set; }

    [JsonProperty("achVerification")]
    public AchVerification? AchVerification { get; set; }

    [JsonProperty("customer")]
    public ProcessorInformationCustomer? Customer { get; set; }

    [JsonProperty("consumerAuthenticationResponse")]
    public ConsumerAuthenticationResponse? ConsumerAuthenticationResponse { get; set; }

    [JsonProperty("systemTraceAuditNumber")]
    public string? SystemTraceAuditNumber { get; set; }

    [JsonProperty("paymentAccountReferenceNumber")]
    public string? PaymentAccountReferenceNumber { get; set; }

    [JsonProperty("transactionIntegrityCode")]
    public string? TransactionIntegrityCode { get; set; }

    [JsonProperty("amexVerbalAuthReferenceNumber")]
    public string? AmexVerbalAuthReferenceNumber { get; set; }

    [JsonProperty("masterCardServiceCode")]
    public string? MasterCardServiceCode { get; set; }

    [JsonProperty("masterCardServiceReplyCode")]
    public string? MasterCardServiceReplyCode { get; set; }

    [JsonProperty("masterCardAuthenticationType")]
    public string? MasterCardAuthenticationType { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("routing")]
    public Routing? Routing { get; set; }

    [JsonProperty("merchantNumber")]
    public string? MerchantNumber { get; set; }

    [JsonProperty("retrievalReferenceNumber")]
    public string? RetrievalReferenceNumber { get; set; }

    [JsonProperty("paymentUrl")]
    public string? PaymentUrl { get; set; }

    [JsonProperty("completeUrl")]
    public string? CompleteUrl { get; set; }

    [JsonProperty("signature")]
    public string? Signature { get; set; }

    [JsonProperty("publicKey")]
    public string? PublicKey { get; set; }

    [JsonProperty("sellerProtection")]
    public SellerProtection? SellerProtection { get; set; }

    [JsonProperty("transactionExpiryDate")]
    public string? TransactionExpiryDate { get; set; }

    [JsonProperty("customUrl")]
    public string? CustomUrl { get; set; }

    [JsonProperty("schemeAssignedId")]
    public string? SchemeAssignedId { get; set; }

    [JsonProperty("deviceUrl")]
    public string? DeviceUrl { get; set; }

    [JsonProperty("disbursementMode")]
    public string? DisbursementMode { get; set; }

    [JsonProperty("updateTimeUtc")]
    public string? UpdateTimeUtc { get; set; }

    [JsonProperty("expirationTimeUtc")]
    public string? ExpirationTimeUtc { get; set; }

    [JsonProperty("orderId")]
    public string? OrderId { get; set; }

    [JsonProperty("orderStatus")]
    public string? OrderStatus { get; set; }

    [JsonProperty("merchantRiskPrediction")]
    public string? MerchantRiskPrediction { get; set; }

    [JsonProperty("network")]
    public Network? Network { get; set; }

    [JsonProperty("cedpVerifiedIndicator")]
    public string? CedpVerifiedIndicator { get; set; }

    [JsonProperty("transactionLinkIdentifier")]
    public string? TransactionLinkIdentifier { get; set; }
}
