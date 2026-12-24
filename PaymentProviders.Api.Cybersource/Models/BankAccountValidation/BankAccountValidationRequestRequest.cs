using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BankAccountValidationRequestRequest
{
    [JsonProperty("clientReferenceInformation")]
    public BankAccountValidationRequestClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("processingInformation")]
    public BankAccountValidationRequestProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public BankAccountValidationRequestPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("tokenInformation")]
    public BankAccountValidationRequestTokenInformation? TokenInformation { get; set; }
}
