using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Rules
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("decision")]
    public string? Decision { get; set; }
}
