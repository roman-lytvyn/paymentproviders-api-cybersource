using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class HeaderStyle
{
    [JsonProperty("fontColor")]
    public string? FontColor { get; set; }

    [JsonProperty("backgroundColor")]
    public string? BackgroundColor { get; set; }
}
