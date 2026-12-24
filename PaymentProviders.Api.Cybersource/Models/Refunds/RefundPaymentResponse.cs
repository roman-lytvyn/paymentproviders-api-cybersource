using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefundPaymentResponse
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
    public RefundPaymentResultClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("refundAmountDetails")]
    public RefundAmountDetails? RefundAmountDetails { get; set; }

    [JsonProperty("processingInformation")]
    public RefundPaymentResultProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("processorInformation")]
    public RefundPaymentResultProcessorInformation? ProcessorInformation { get; set; }

    [JsonProperty("orderInformation")]
    public RefundPaymentResultOrderInformation? OrderInformation { get; set; }

    [JsonProperty("pointOfSaleInformation")]
    public CapturePaymentResultPointOfSaleInformation? PointOfSaleInformation { get; set; }

    [JsonProperty("errorInformation")]
    public RefundPaymentResultErrorInformation? ErrorInformation { get; set; }
}
