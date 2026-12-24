using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BankAccountValidationRequestResponse
{
    [JsonProperty("clientReferenceInformation")]
    public BankAccountValidationRequestClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("requestId")]
    public string? RequestId { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("bankAccountValidation")]
    public BankAccountValidation? BankAccountValidation { get; set; }
}
