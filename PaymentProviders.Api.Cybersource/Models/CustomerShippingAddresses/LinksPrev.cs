using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class LinksPrev
{
    [JsonProperty("href")]
    public string? Href { get; set; }
}
