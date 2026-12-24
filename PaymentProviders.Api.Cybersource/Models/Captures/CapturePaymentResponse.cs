using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CapturePaymentResponse
{
    [JsonProperty("_links")]
    public CapturePaymentResultLinks? Links { get; set; }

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

    [JsonProperty("processorInformation")]
    public CapturePaymentResultProcessorInformation? ProcessorInformation { get; set; }

    [JsonProperty("orderInformation")]
    public CapturePaymentResultOrderInformation? OrderInformation { get; set; }

    [JsonProperty("pointOfSaleInformation")]
    public CapturePaymentResultPointOfSaleInformation? PointOfSaleInformation { get; set; }

    [JsonProperty("processingInformation")]
    public CapturePaymentResultProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("embeddedActions")]
    public CapturePaymentResultEmbeddedActions? EmbeddedActions { get; set; }
}
