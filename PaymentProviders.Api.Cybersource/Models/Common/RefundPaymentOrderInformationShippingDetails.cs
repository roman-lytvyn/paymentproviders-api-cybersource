using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefundPaymentOrderInformationShippingDetails
{
    [JsonProperty("shipFromPostalCode")]
    public string? ShipFromPostalCode { get; set; }
}
