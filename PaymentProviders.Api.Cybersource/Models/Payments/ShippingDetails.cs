using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ShippingDetails
{
    [JsonProperty("giftWrap")]
    public bool? GiftWrap { get; set; }

    [JsonProperty("shippingMethod")]
    public string? ShippingMethod { get; set; }

    [JsonProperty("shipFromPostalCode")]
    public string? ShipFromPostalCode { get; set; }

    [JsonProperty("shippingCarrier")]
    public string? ShippingCarrier { get; set; }
}
