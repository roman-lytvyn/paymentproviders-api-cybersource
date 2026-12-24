using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefundPaymentRequest
{
    [JsonProperty("clientReferenceInformation")]
    public RefundPaymentClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("processingInformation")]
    public RefundPaymentProcessingInformation? ProcessingInformation { get; set; }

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
    public RefundPaymentPointOfSaleInformation? PointOfSaleInformation { get; set; }

    [JsonProperty("merchantDefinedInformation")]
    public List<MerchantDefinedInformation>? MerchantDefinedInformation { get; set; }

    [JsonProperty("travelInformation")]
    public RefundPaymentTravelInformation? TravelInformation { get; set; }

    [JsonProperty("promotionInformation")]
    public PromotionInformation? PromotionInformation { get; set; }

    [JsonProperty("processorInformation")]
    public MitReversalProcessorInformation? ProcessorInformation { get; set; }
}
