using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Color
{
    [JsonProperty("border")]
    public string? Border { get; set; }

    [JsonProperty("borderSelected")]
    public string? BorderSelected { get; set; }

    [JsonProperty("button")]
    public string? Button { get; set; }

    [JsonProperty("buttonText")]
    public string? ButtonText { get; set; }

    [JsonProperty("checkbox")]
    public string? Checkbox { get; set; }

    [JsonProperty("checkboxCheckMark")]
    public string? CheckboxCheckMark { get; set; }

    [JsonProperty("header")]
    public string? Header { get; set; }

    [JsonProperty("link")]
    public string? Link { get; set; }

    [JsonProperty("text")]
    public string? Text { get; set; }
}
