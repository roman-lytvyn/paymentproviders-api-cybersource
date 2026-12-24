using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class DefaultShippingAddressLinksSelf
{
    [JsonProperty("href")]
    public string? Href { get; set; }
}
