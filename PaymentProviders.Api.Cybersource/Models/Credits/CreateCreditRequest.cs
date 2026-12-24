using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateCreditRequest
{
    [JsonProperty("clientReferenceInformation")]
    public ClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("processingInformation")]
    public CreateCreditProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public RefundPaymentPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("orderInformation")]
    public RefundPaymentOrderInformation? OrderInformation { get; set; }

    [JsonProperty("buyerInformation")]
    public CapturePaymentBuyerInformation? BuyerInformation { get; set; }

    [JsonProperty("deviceInformation")]
    public CapturePaymentDeviceInformation? DeviceInformation { get; set; }

    [JsonProperty("merchantInformation")]
    public RefundPaymentMerchantInformation? MerchantInformation { get; set; }

    [JsonProperty("aggregatorInformation")]
    public CapturePaymentAggregatorInformation? AggregatorInformation { get; set; }

    [JsonProperty("pointOfSaleInformation")]
    public PointOfSaleInformation? PointOfSaleInformation { get; set; }

    [JsonProperty("merchantDefinedInformation")]
    public List<MerchantDefinedInformation>? MerchantDefinedInformation { get; set; }

    [JsonProperty("merchantDefinedSecureInformation")]
    public MerchantDefinedSecureInformation? MerchantDefinedSecureInformation { get; set; }

    [JsonProperty("installmentInformation")]
    public CreateCreditInstallmentInformation? InstallmentInformation { get; set; }

    [JsonProperty("travelInformation")]
    public CapturePaymentTravelInformation? TravelInformation { get; set; }

    [JsonProperty("recipientInformation")]
    public CreateCreditRecipientInformation? RecipientInformation { get; set; }

    [JsonProperty("senderInformation")]
    public CreateCreditSenderInformation? SenderInformation { get; set; }

    [JsonProperty("promotionInformation")]
    public PromotionInformation? PromotionInformation { get; set; }

    [JsonProperty("processorInformation")]
    public MitReversalProcessorInformation? ProcessorInformation { get; set; }

    [JsonProperty("tokenInformation")]
    public CreateCreditTokenInformation? TokenInformation { get; set; }
}
