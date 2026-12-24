using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class MitVoidRequest
{
    [JsonProperty("clientReferenceInformation")]
    public ClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public VoidPaymentPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("orderInformation")]
    public VoidPaymentOrderInformation? OrderInformation { get; set; }

    [JsonProperty("processingInformation")]
    public MitVoidProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("pointOfSaleInformation")]
    public PointOfSaleInformation? PointOfSaleInformation { get; set; }
}
