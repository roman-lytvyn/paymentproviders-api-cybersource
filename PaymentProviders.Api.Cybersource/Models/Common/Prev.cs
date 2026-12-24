using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Prev
{
    [JsonProperty("href")]
    public string? Href { get; set; }
}
