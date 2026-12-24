using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateCreditResponse
{
    [JsonProperty("_links")]
    public RefundPaymentResultLinks? Links { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("reconciliationId")]
    public string? ReconciliationId { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public CreatePaymentResultClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("creditAmountDetails")]
    public CreditAmountDetails? CreditAmountDetails { get; set; }

    [JsonProperty("processingInformation")]
    public CreateCreditResultProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("processorInformation")]
    public RefundPaymentResultProcessorInformation? ProcessorInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public CreateCreditResultPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("orderInformation")]
    public RefundPaymentResultOrderInformation? OrderInformation { get; set; }

    [JsonProperty("merchantInformation")]
    public CreateCreditResultMerchantInformation? MerchantInformation { get; set; }

    [JsonProperty("clearingInformation")]
    public ClearingInformation? ClearingInformation { get; set; }

    [JsonProperty("pointOfSaleInformation")]
    public CapturePaymentResultPointOfSaleInformation? PointOfSaleInformation { get; set; }

    [JsonProperty("tokenInformation")]
    public CreateCreditResultTokenInformation? TokenInformation { get; set; }

    [JsonProperty("paymentAccountInformation")]
    public CreateCreditResultPaymentAccountInformation? PaymentAccountInformation { get; set; }

    [JsonProperty("errorInformation")]
    public RefundPaymentResultErrorInformation? ErrorInformation { get; set; }
}
