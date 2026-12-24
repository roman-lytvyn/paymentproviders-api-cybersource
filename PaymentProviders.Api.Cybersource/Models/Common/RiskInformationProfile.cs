using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RiskInformationProfile
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("desinationQueue")]
    public string? DesinationQueue { get; set; }

    [JsonProperty("selectorRule")]
    public string? SelectorRule { get; set; }
}
