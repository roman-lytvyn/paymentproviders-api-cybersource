using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentType
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("subTypeName")]
    public string? SubTypeName { get; set; }

    [JsonProperty("method")]
    public Method? Method { get; set; }
}
