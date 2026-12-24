using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AcquirerInformation
{
    [JsonProperty("acquirerBin")]
    public string? AcquirerBin { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("password")]
    public string? Password { get; set; }

    [JsonProperty("merchantId")]
    public string? MerchantId { get; set; }

    [JsonProperty("acquirerMerchantId")]
    public string? AcquirerMerchantId { get; set; }
}
