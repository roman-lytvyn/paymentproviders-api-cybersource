using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Processor
{
    [JsonProperty("name")]
    public string? Name { get; set; }
}
