using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OctCreatePaymentResponse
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
    public OctCreatePaymentResultErrorInformation? ErrorInformation { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public CreatePaymentResultClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("merchantInformation")]
    public OctCreatePaymentResultMerchantInformation? MerchantInformation { get; set; }

    [JsonProperty("orderInformation")]
    public OctCreatePaymentResultOrderInformation? OrderInformation { get; set; }

    [JsonProperty("processorInformation")]
    public OctCreatePaymentResultProcessorInformation? ProcessorInformation { get; set; }

    [JsonProperty("recipientInformation")]
    public OctCreatePaymentResultRecipientInformation? RecipientInformation { get; set; }

    [JsonProperty("issuerInformation")]
    public OctCreatePaymentResultIssuerInformation? IssuerInformation { get; set; }

    [JsonProperty("tokenInformation")]
    public CreatePaymentResultTokenInformation? TokenInformation { get; set; }

    [JsonProperty("processingInformation")]
    public OctCreatePaymentResultProcessingInformation? ProcessingInformation { get; set; }
}
