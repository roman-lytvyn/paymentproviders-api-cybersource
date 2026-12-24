using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RetrieveOrDeletePaymentTokenRequest
{
    [JsonProperty("processingInformation")]
    public RetrieveOrDeletePaymentTokenProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public RetrieveOrDeletePaymentTokenPaymentInformation? PaymentInformation { get; set; }
}
