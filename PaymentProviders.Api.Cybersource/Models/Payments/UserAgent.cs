using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class UserAgent
{
    [JsonProperty("url")]
    public string? Url { get; set; }

    [JsonProperty("width")]
    public long? Width { get; set; }
}
