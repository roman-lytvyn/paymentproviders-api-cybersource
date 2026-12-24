using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Method
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }
}
