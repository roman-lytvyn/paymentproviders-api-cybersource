using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CustomerEmbedded
{
    [JsonProperty("defaultPaymentInstrument")]
    public EmbeddedDefaultPaymentInstrument? DefaultPaymentInstrument { get; set; }

    [JsonProperty("defaultShippingAddress")]
    public EmbeddedDefaultShippingAddress? DefaultShippingAddress { get; set; }
}
