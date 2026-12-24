using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class EmvTags
{
    [JsonProperty("tag")]
    public string? Tag { get; set; }

    [JsonProperty("value")]
    public string? Value { get; set; }

    [JsonProperty("source")]
    public string? Source { get; set; }
}
