using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RiskInformationExternalScore
{
    [JsonProperty("value")]
    public decimal? Value { get; set; }

    [JsonProperty("providerName")]
    public string? ProviderName { get; set; }
}
