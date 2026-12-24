using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ReversalAmountDetails
{
    [JsonProperty("reversedAmount")]
    public string? ReversedAmount { get; set; }

    [JsonProperty("originalTransactionAmount")]
    public string? OriginalTransactionAmount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
