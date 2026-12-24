using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class LinksShippingAddress
{
    [JsonProperty("href")]
    public string? Href { get; set; }
}
