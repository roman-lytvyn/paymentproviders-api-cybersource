using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderRequestResultOrderInformation
{
    [JsonProperty("billTo")]
    public CreateOrderRequestResultOrderInformationBillTo? BillTo { get; set; }

    [JsonProperty("shipTo")]
    public CreateOrderRequestResultOrderInformationShipTo? ShipTo { get; set; }

    [JsonProperty("amountDetails")]
    public CreateOrderRequestResultOrderInformationAmountDetails? AmountDetails { get; set; }

    [JsonProperty("shippingDetails")]
    public CreateOrderRequestResultOrderInformationShippingDetails? ShippingDetails { get; set; }
}
