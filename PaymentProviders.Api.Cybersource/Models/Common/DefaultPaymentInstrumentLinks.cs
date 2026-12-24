using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class DefaultPaymentInstrumentLinks
{
    [JsonProperty("self")]
    public DefaultPaymentInstrumentLinksSelf? Self { get; set; }

    [JsonProperty("customer")]
    public LinksSelf? Customer { get; set; }
}
