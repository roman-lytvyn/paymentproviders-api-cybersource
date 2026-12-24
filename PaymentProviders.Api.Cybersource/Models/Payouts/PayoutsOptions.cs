using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PayoutsOptions
{
    [JsonProperty("acquirerMerchantId")]
    public string? AcquirerMerchantId { get; set; }

    [JsonProperty("acquirerBin")]
    public string? AcquirerBin { get; set; }

    [JsonProperty("retrievalReferenceNumber")]
    public string? RetrievalReferenceNumber { get; set; }

    [JsonProperty("accountFundingReferenceId")]
    public string? AccountFundingReferenceId { get; set; }

    [JsonProperty("deferredDateTime")]
    public string? DeferredDateTime { get; set; }
}
