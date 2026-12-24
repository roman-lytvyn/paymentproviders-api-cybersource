using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AuthorizationOptionsInitiatorMerchantInitiatedTransaction
{
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    [JsonProperty("previousTransactionId")]
    public string? PreviousTransactionId { get; set; }

    [JsonProperty("originalAuthorizedAmount")]
    public string? OriginalAuthorizedAmount { get; set; }

    [JsonProperty("agreementId")]
    public string? AgreementId { get; set; }
}
