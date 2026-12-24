using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class VoidPaymentMerchantInformation
{
    [JsonProperty("transactionLocalDateTime")]
    public string? TransactionLocalDateTime { get; set; }
}
