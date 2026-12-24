using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PayoutOptions
{
    [JsonProperty("payoutInquiry")]
    public bool? PayoutInquiry { get; set; }

    [JsonProperty("networkId")]
    public string? NetworkId { get; set; }

    [JsonProperty("acquirerBin")]
    public string? AcquirerBin { get; set; }
}
