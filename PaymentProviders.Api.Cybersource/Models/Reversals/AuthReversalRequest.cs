using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AuthReversalRequest
{
    [JsonProperty("clientReferenceInformation")]
    public AuthReversalClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("reversalInformation")]
    public ReversalInformation? ReversalInformation { get; set; }

    [JsonProperty("processingInformation")]
    public AuthReversalProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("orderInformation")]
    public AuthReversalOrderInformation? OrderInformation { get; set; }

    [JsonProperty("pointOfSaleInformation")]
    public PointOfSaleInformation? PointOfSaleInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public AuthReversalPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("deviceInformation")]
    public AuthReversalDeviceInformation? DeviceInformation { get; set; }

    [JsonProperty("processorInformation")]
    public Reversal? ProcessorInformation { get; set; }
}
