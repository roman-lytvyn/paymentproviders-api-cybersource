using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CapturePaymentRequest
{
    [JsonProperty("clientReferenceInformation")]
    public ClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("processingInformation")]
    public CapturePaymentProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public CapturePaymentPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("orderInformation")]
    public CapturePaymentOrderInformation? OrderInformation { get; set; }

    [JsonProperty("buyerInformation")]
    public CapturePaymentBuyerInformation? BuyerInformation { get; set; }

    [JsonProperty("deviceInformation")]
    public CapturePaymentDeviceInformation? DeviceInformation { get; set; }

    [JsonProperty("merchantInformation")]
    public CapturePaymentMerchantInformation? MerchantInformation { get; set; }

    [JsonProperty("aggregatorInformation")]
    public CapturePaymentAggregatorInformation? AggregatorInformation { get; set; }

    [JsonProperty("pointOfSaleInformation")]
    public PointOfSaleInformation? PointOfSaleInformation { get; set; }

    [JsonProperty("merchantDefinedInformation")]
    public List<MerchantDefinedInformation>? MerchantDefinedInformation { get; set; }

    [JsonProperty("merchantDefinedSecureInformation")]
    public MerchantDefinedSecureInformation? MerchantDefinedSecureInformation { get; set; }

    [JsonProperty("installmentInformation")]
    public CapturePaymentInstallmentInformation? InstallmentInformation { get; set; }

    [JsonProperty("travelInformation")]
    public CapturePaymentTravelInformation? TravelInformation { get; set; }

    [JsonProperty("promotionInformation")]
    public PromotionInformation? PromotionInformation { get; set; }

    [JsonProperty("processorInformation")]
    public CapturePaymentProcessorInformation? ProcessorInformation { get; set; }
}
