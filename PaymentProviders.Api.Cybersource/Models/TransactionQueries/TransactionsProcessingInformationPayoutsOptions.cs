using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionsProcessingInformationPayoutsOptions
{
    [JsonProperty("acquirerMerchantId")]
    public string? AcquirerMerchantId { get; set; }
}
