using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class FundingOptionsInitiator
{
    [JsonProperty("type")]
    public string? Type { get; set; }
}
