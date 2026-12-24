using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class DefaultShippingAddressLinks
{
    [JsonProperty("self")]
    public DefaultShippingAddressLinksSelf? Self { get; set; }

    [JsonProperty("customer")]
    public LinksCustomer? Customer { get; set; }
}
