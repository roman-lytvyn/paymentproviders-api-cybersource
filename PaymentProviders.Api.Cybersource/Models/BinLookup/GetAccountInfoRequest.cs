using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetAccountInfoRequest
{
    [JsonProperty("clientReferenceInformation")]
    public GetAccountInfoClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public GetAccountInfoPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("tokenInformation")]
    public GetAccountInfoTokenInformation? TokenInformation { get; set; }

    [JsonProperty("processingInformation")]
    public GetAccountInfoProcessingInformation? ProcessingInformation { get; set; }
}
