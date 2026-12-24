using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionDetails
{
    [JsonProperty("transactionId")]
    public string? TransactionId { get; set; }

    [JsonProperty("amount")]
    public string? Amount { get; set; }
}
