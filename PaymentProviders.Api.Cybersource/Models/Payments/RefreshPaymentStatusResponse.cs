using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefreshPaymentStatusResponse
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("updateTimeUtc")]
    public string? UpdateTimeUtc { get; set; }

    [JsonProperty("processorInformation")]
    public RefreshPaymentStatusResultProcessorInformation? ProcessorInformation { get; set; }

    [JsonProperty("reconciliationId")]
    public string? ReconciliationId { get; set; }

    [JsonProperty("paymentInformation")]
    public RefreshPaymentStatusResultPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("orderInformation")]
    public RefreshPaymentStatusResultOrderInformation? OrderInformation { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public IncrementAuthResultClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("issuerInformation")]
    public RefreshPaymentStatusResultIssuerInformation? IssuerInformation { get; set; }

    [JsonProperty("errorInformation")]
    public RefreshPaymentStatusResultErrorInformation? ErrorInformation { get; set; }
}
