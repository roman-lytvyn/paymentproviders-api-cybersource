using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class MultiProcessorRouting
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("responseCode")]
    public string? ResponseCode { get; set; }

    [JsonProperty("reasonCode")]
    public string? ReasonCode { get; set; }

    [JsonProperty("sequence")]
    public string? Sequence { get; set; }
}
