using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class VoidCaptureResponse
{
    [JsonProperty("_links")]
    public IncrementAuthResultLinks? Links { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public CreatePaymentResultClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("voidAmountDetails")]
    public VoidAmountDetails? VoidAmountDetails { get; set; }

    [JsonProperty("processorInformation")]
    public VoidPaymentResultProcessorInformation? ProcessorInformation { get; set; }

    [JsonProperty("reconciliationId")]
    public string? ReconciliationId { get; set; }
}
