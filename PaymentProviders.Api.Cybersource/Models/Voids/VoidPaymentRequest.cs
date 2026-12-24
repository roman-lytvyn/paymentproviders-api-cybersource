using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class VoidPaymentRequest
{
    [JsonProperty("clientReferenceInformation")]
    public AuthReversalClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public VoidPaymentPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("orderInformation")]
    public VoidPaymentOrderInformation? OrderInformation { get; set; }

    [JsonProperty("agreementInformation")]
    public VoidPaymentAgreementInformation? AgreementInformation { get; set; }

    [JsonProperty("merchantInformation")]
    public VoidPaymentMerchantInformation? MerchantInformation { get; set; }

    [JsonProperty("processingInformation")]
    public VoidPaymentProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("pointOfSaleInformation")]
    public PointOfSaleInformation? PointOfSaleInformation { get; set; }
}
