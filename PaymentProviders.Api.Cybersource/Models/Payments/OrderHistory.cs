using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OrderHistory
{
    [JsonProperty("purchasedAt")]
    public string? PurchasedAt { get; set; }

    [JsonProperty("amount")]
    public string? Amount { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("buyer")]
    public Buyer? Buyer { get; set; }

    [JsonProperty("shipTo")]
    public OrderHistoryShipTo? ShipTo { get; set; }
}
