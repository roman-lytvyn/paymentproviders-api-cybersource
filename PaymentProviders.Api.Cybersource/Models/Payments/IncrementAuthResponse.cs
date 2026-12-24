using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class IncrementAuthResponse
{
    [JsonProperty("_links")]
    public IncrementAuthResultLinks? Links { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("reconciliationId")]
    public string? ReconciliationId { get; set; }

    [JsonProperty("errorInformation")]
    public IncrementAuthResultErrorInformation? ErrorInformation { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public IncrementAuthResultClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("processorInformation")]
    public IncrementAuthResultProcessorInformation? ProcessorInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public IncrementAuthResultPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("orderInformation")]
    public IncrementAuthResultOrderInformation? OrderInformation { get; set; }
}
