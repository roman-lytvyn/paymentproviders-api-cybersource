using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class DecisionInformation
{
    [JsonProperty("decision")]
    public string? Decision { get; set; }

    [JsonProperty("comments")]
    public string? Comments { get; set; }
}
