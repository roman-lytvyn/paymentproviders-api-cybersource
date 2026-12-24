using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCaseAcquirerInformation
{
    [JsonProperty("acquirerBin")]
    public string? AcquirerBin { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("password")]
    public string? Password { get; set; }

    [JsonProperty("merchantId")]
    public string? MerchantId { get; set; }
}
