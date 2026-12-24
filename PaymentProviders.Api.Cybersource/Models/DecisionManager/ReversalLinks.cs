using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ReversalLinks
{
    [JsonProperty("self")]
    public ReversalLinksSelf? Self { get; set; }
}
