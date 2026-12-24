using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OrderInformationShippingDetails
{
    [JsonProperty("shipFromPostalCode")]
    public string? ShipFromPostalCode { get; set; }

    [JsonProperty("trackingNumber")]
    public string? TrackingNumber { get; set; }

    [JsonProperty("trackingUrl")]
    public string? TrackingUrl { get; set; }

    [JsonProperty("shippingCarrier")]
    public string? ShippingCarrier { get; set; }

    [JsonProperty("estimatedDeliveryDate")]
    public string? EstimatedDeliveryDate { get; set; }

    [JsonProperty("shippingMethod")]
    public string? ShippingMethod { get; set; }
}
