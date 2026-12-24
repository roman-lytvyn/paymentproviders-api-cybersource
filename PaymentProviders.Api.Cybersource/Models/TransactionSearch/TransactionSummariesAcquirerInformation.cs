using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionSummariesAcquirerInformation
{
    [JsonProperty("acquirerMerchantId")]
    public string? AcquirerMerchantId { get; set; }
}
