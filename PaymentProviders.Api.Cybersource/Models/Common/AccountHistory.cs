using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AccountHistory
{
    [JsonProperty("firstUseOfShippingAddress")]
    public bool? FirstUseOfShippingAddress { get; set; }

    [JsonProperty("shippingAddressUsageDate")]
    public string? ShippingAddressUsageDate { get; set; }
}
