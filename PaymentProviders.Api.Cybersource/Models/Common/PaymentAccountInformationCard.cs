using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentAccountInformationCard
{
    [JsonProperty("suffix")]
    public string? Suffix { get; set; }

    [JsonProperty("expirationMonth")]
    public string? ExpirationMonth { get; set; }

    [JsonProperty("expirationYear")]
    public string? ExpirationYear { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("prefix")]
    public string? Prefix { get; set; }

    [JsonProperty("hashedNumber")]
    public string? HashedNumber { get; set; }
}
