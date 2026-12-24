using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AuthReversalResponse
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

    [JsonProperty("clientReferenceInformation")]
    public CreatePaymentResultClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("reversalAmountDetails")]
    public ReversalAmountDetails? ReversalAmountDetails { get; set; }

    [JsonProperty("processorInformation")]
    public AuthReversalResultProcessorInformation? ProcessorInformation { get; set; }

    [JsonProperty("issuerInformation")]
    public AuthReversalResultIssuerInformation? IssuerInformation { get; set; }

    [JsonProperty("authorizationInformation")]
    public AuthorizationInformation? AuthorizationInformation { get; set; }

    [JsonProperty("pointOfSaleInformation")]
    public AuthReversalResultPointOfSaleInformation? PointOfSaleInformation { get; set; }
}
