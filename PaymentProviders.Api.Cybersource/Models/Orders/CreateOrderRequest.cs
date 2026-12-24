using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderRequest
{
    [JsonProperty("clientReferenceInformation")]
    public CreateOrderClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("processingInformation")]
    public CreateOrderProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("merchantInformation")]
    public CreateOrderMerchantInformation? MerchantInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public CreateOrderPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("orderInformation")]
    public CreateOrderOrderInformation? OrderInformation { get; set; }

    [JsonProperty("buyerInformation")]
    public CreateOrderBuyerInformation? BuyerInformation { get; set; }

    [JsonProperty("senderInformation")]
    public CreateOrderSenderInformation? SenderInformation { get; set; }

    [JsonProperty("eventInformation")]
    public EventInformation? EventInformation { get; set; }

    [JsonProperty("travelInformation")]
    public CreateOrderTravelInformation? TravelInformation { get; set; }

    [JsonProperty("recipientInformation")]
    public CreateOrderRecipientInformation? RecipientInformation { get; set; }
}
