using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class UpdateSessionRequestResponse
{
    [JsonProperty("_links")]
    public Links? Links { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("reconciliationId")]
    public string? ReconciliationId { get; set; }

    [JsonProperty("errorInformation")]
    public ErrorInformation? ErrorInformation { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public CreatePaymentResultClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("processorInformation")]
    public CreateSessionRequestResultProcessorInformation? ProcessorInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public CreateSessionRequestResultPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("orderInformation")]
    public CreateSessionRequestResultOrderInformation? OrderInformation { get; set; }
}
