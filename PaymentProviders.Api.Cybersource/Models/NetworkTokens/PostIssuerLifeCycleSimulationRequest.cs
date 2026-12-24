using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PostIssuerLifeCycleSimulationRequest
{
    [JsonProperty("state")]
    public string? State { get; set; }

    [JsonProperty("card")]
    public PostIssuerLifeCycleSimulationCard? Card { get; set; }

    [JsonProperty("metadata")]
    public PostIssuerLifeCycleSimulationMetadata? Metadata { get; set; }
}
