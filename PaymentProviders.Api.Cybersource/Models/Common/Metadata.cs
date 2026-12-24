using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Metadata
{
    [JsonProperty("creator")]
    public string? Creator { get; set; }
}
