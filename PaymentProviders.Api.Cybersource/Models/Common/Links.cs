using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Links
{
    [JsonProperty("self")]
    public Self? Self { get; set; }

    [JsonProperty("reversal")]
    public Self? Reversal { get; set; }

    [JsonProperty("capture")]
    public Self? Capture { get; set; }

    [JsonProperty("customer")]
    public Self? Customer { get; set; }

    [JsonProperty("paymentInstrument")]
    public Self? PaymentInstrument { get; set; }

    [JsonProperty("shippingAddress")]
    public Self? ShippingAddress { get; set; }

    [JsonProperty("instrumentIdentifier")]
    public Self? InstrumentIdentifier { get; set; }
}
