using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class InitiatorMerchantInitiatedTransaction
{
    [JsonProperty("previousTransactionId")]
    public string? PreviousTransactionId { get; set; }

    [JsonProperty("originalAuthorizedAmount")]
    public string? OriginalAuthorizedAmount { get; set; }
}
