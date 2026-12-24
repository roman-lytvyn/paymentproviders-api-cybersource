using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultOrderInformationShippingDetails
{
    [JsonProperty("giftWrap")]
    public bool? GiftWrap { get; set; }

    [JsonProperty("shippingMethod")]
    public string? ShippingMethod { get; set; }
}
