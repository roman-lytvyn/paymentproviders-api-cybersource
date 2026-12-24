using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class IncrementAuthMerchantInformation
{
    [JsonProperty("transactionLocalDateTime")]
    public string? TransactionLocalDateTime { get; set; }
}
