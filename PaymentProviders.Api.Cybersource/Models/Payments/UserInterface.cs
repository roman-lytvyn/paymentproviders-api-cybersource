using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class UserInterface
{
    [JsonProperty("borderRadius")]
    public string? BorderRadius { get; set; }

    [JsonProperty("theme")]
    public string? Theme { get; set; }

    [JsonProperty("color")]
    public Color? Color { get; set; }
}
