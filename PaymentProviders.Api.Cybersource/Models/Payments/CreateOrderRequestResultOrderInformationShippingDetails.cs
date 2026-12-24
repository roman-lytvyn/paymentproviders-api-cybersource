using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderRequestResultOrderInformationShippingDetails
{
    [JsonProperty("shippingMethod")]
    public string? ShippingMethod { get; set; }
}
