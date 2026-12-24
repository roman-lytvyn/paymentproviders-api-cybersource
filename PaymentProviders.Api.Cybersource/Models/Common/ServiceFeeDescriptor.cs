using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ServiceFeeDescriptor
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("contact")]
    public string? Contact { get; set; }

    [JsonProperty("state")]
    public string? State { get; set; }
}
