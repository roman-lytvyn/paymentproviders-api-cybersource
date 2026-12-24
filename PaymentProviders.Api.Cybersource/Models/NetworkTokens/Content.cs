using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Content
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("data")]
    public string? Data { get; set; }

    [JsonProperty("width")]
    public long? Width { get; set; }

    [JsonProperty("height")]
    public long? Height { get; set; }
}
