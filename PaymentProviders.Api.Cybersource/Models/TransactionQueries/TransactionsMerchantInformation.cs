using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionsMerchantInformation
{
    [JsonProperty("merchantName")]
    public string? MerchantName { get; set; }
}
