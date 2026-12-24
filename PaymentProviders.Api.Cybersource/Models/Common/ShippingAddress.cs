using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ShippingAddress
{
    [JsonProperty("id")]
    public string? Id { get; set; }
}
