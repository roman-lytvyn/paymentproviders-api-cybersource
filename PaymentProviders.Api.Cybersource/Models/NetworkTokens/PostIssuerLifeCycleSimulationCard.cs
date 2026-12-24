using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PostIssuerLifeCycleSimulationCard
{
    [JsonProperty("last4")]
    public string? Last4 { get; set; }

    [JsonProperty("expirationMonth")]
    public string? ExpirationMonth { get; set; }

    [JsonProperty("expirationYear")]
    public string? ExpirationYear { get; set; }
}
