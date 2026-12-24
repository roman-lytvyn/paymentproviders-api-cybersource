using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePushFundsTransferRequest
{
    [JsonProperty("aggregatorInformation")]
    public OctCreatePaymentAggregatorInformation? AggregatorInformation { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public CreatePushFundsTransferClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("orderInformation")]
    public CreatePushFundsTransferOrderInformation? OrderInformation { get; set; }

    [JsonProperty("processingInformation")]
    public CreatePushFundsTransferProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("recipientInformation")]
    public CreatePushFundsTransferRecipientInformation? RecipientInformation { get; set; }

    [JsonProperty("senderInformation")]
    public CreatePushFundsTransferSenderInformation? SenderInformation { get; set; }

    [JsonProperty("merchantInformation")]
    public CreatePushFundsTransferMerchantInformation? MerchantInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public CreatePushFundsTransferPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("pointOfServiceInformation")]
    public PointOfServiceInformation? PointOfServiceInformation { get; set; }
}
