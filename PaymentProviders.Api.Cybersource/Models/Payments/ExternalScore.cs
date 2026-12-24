using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ExternalScore
{
    [JsonProperty("value")]
    public decimal? Value { get; set; }

    [JsonProperty("providerName")]
    public string? ProviderName { get; set; }
}
