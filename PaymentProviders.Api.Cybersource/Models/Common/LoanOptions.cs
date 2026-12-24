using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class LoanOptions
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("assetType")]
    public string? AssetType { get; set; }
}
