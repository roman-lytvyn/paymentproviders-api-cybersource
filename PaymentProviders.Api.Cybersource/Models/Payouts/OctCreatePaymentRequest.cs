using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OctCreatePaymentRequest
{
    [JsonProperty("clientReferenceInformation")]
    public OctCreatePaymentClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("orderInformation")]
    public OctCreatePaymentOrderInformation? OrderInformation { get; set; }

    [JsonProperty("merchantInformation")]
    public OctCreatePaymentMerchantInformation? MerchantInformation { get; set; }

    [JsonProperty("recipientInformation")]
    public OctCreatePaymentRecipientInformation? RecipientInformation { get; set; }

    [JsonProperty("senderInformation")]
    public OctCreatePaymentSenderInformation? SenderInformation { get; set; }

    [JsonProperty("processingInformation")]
    public OctCreatePaymentProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public OctCreatePaymentPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("aggregatorInformation")]
    public OctCreatePaymentAggregatorInformation? AggregatorInformation { get; set; }
}
