using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PayerAuthSetupRequest
{
    [JsonProperty("clientReferenceInformation")]
    public CreateBundledDecisionManagerCaseClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public PayerAuthSetupPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("processingInformation")]
    public PayerAuthSetupProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("tokenInformation")]
    public PayerAuthSetupTokenInformation? TokenInformation { get; set; }
}
