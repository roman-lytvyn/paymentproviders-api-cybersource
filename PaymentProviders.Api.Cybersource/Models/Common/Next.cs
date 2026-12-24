using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Next
{
    [JsonProperty("href")]
    public string? Href { get; set; }
}
