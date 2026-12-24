using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefreshPaymentStatusRequest
{
    [JsonProperty("paymentInformation")]
    public RefreshPaymentStatusPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public RefreshPaymentStatusClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("agreementInformation")]
    public RefreshPaymentStatusAgreementInformation? AgreementInformation { get; set; }

    [JsonProperty("processingInformation")]
    public RefreshPaymentStatusProcessingInformation? ProcessingInformation { get; set; }
}
