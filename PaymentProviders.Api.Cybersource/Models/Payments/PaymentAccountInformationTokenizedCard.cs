using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentAccountInformationTokenizedCard
{
    [JsonProperty("prefix")]
    public string? Prefix { get; set; }

    [JsonProperty("suffix")]
    public string? Suffix { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("assuranceLevel")]
    public string? AssuranceLevel { get; set; }

    [JsonProperty("expirationMonth")]
    public string? ExpirationMonth { get; set; }

    [JsonProperty("expirationYear")]
    public string? ExpirationYear { get; set; }

    [JsonProperty("requestorId")]
    public string? RequestorId { get; set; }

    [JsonProperty("assuranceMethod")]
    public string? AssuranceMethod { get; set; }
}
