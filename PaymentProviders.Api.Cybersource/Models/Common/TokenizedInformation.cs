using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TokenizedInformation
{
    [JsonProperty("requestorID")]
    public string? RequestorID { get; set; }

    [JsonProperty("transactionType")]
    public string? TransactionType { get; set; }
}
