using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderRequestResponse
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public IncrementAuthResultClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("processorInformation")]
    public CreateOrderRequestResultProcessorInformation? ProcessorInformation { get; set; }

    [JsonProperty("orderInformation")]
    public CreateOrderRequestResultOrderInformation? OrderInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public CreateOrderRequestResultPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("processingInformation")]
    public CreateOrderRequestResultProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("buyerInformation")]
    public CreateOrderRequestResultBuyerInformation? BuyerInformation { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("reconciliationId")]
    public string? ReconciliationId { get; set; }

    [JsonProperty("riskInformation")]
    public ProcessorResults? RiskInformation { get; set; }
}
