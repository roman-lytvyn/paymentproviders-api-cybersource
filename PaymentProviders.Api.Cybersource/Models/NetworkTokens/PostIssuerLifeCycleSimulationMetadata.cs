using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PostIssuerLifeCycleSimulationMetadata
{
    [JsonProperty("cardArt")]
    public MetadataCardArt? CardArt { get; set; }
}
