using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Last
{
    [JsonProperty("href")]
    public string? Href { get; set; }
}
