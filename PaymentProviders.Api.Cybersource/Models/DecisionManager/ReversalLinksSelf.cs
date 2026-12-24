using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ReversalLinksSelf
{
    [JsonProperty("href")]
    public string? Href { get; set; }

    [JsonProperty("method")]
    public string? Method { get; set; }
}
