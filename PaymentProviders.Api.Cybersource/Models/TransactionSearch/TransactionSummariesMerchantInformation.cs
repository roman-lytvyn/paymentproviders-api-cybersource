using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionSummariesMerchantInformation
{
    [JsonProperty("resellerId")]
    public string? ResellerId { get; set; }

    [JsonProperty("acquirerId")]
    public string? AcquirerId { get; set; }
}
