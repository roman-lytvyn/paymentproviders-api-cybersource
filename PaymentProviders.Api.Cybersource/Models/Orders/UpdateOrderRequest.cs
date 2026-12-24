using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class UpdateOrderRequest
{
    [JsonProperty("clientReferenceInformation")]
    public CreateOrderClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("orderInformation")]
    public UpdateOrderOrderInformation? OrderInformation { get; set; }

    [JsonProperty("merchantInformation")]
    public UpdateOrderMerchantInformation? MerchantInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public UpdateOrderPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("processingInformation")]
    public UpdateOrderProcessingInformation? ProcessingInformation { get; set; }
}
