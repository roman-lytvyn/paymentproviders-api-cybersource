using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Weights
{
    [JsonProperty("address")]
    public string? Address { get; set; }

    [JsonProperty("company")]
    public string? Company { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }
}
