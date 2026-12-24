using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderRequestRequest
{
    [JsonProperty("clientReferenceInformation")]
    public IncrementAuthResultClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("processingInformation")]
    public CreateOrderRequestProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public CreateOrderRequestPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("orderInformation")]
    public CreateOrderRequestOrderInformation? OrderInformation { get; set; }
}
