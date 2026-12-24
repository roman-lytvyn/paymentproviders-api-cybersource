using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CustomerLinks
{
    [JsonProperty("self")]
    public LinksSelf? Self { get; set; }

    [JsonProperty("paymentInstruments")]
    public PaymentInstruments? PaymentInstruments { get; set; }

    [JsonProperty("shippingAddress")]
    public LinksShippingAddress? ShippingAddress { get; set; }
}
