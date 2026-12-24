using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetFollowOnSubscriptionResultShippingAddress
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("shipTo")]
    public ShippingAddressShipTo? ShipTo { get; set; }
}
