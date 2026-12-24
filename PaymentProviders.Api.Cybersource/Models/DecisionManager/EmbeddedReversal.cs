using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class EmbeddedReversal
{
    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("_links")]
    public ReversalLinks? Links { get; set; }
}
