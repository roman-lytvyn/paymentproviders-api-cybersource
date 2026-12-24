using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderResponse
{
    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("updateTimeUtc")]
    public string? UpdateTimeUtc { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("reconciliationId")]
    public string? ReconciliationId { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public IncrementAuthResultClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("processorInformation")]
    public CreateOrderResultProcessorInformation? ProcessorInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public CreateOrderRequestResultPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("buyerInformation")]
    public CreateOrderResultBuyerInformation? BuyerInformation { get; set; }
}
