using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OriginatorInitiatedTransaction
{
    [JsonProperty("originalTransactionId")]
    public string? OriginalTransactionId { get; set; }

    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
