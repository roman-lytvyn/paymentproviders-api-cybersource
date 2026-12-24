using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class DefaultPaymentInstrumentEmbedded
{
    [JsonProperty("instrumentIdentifier")]
    public EmbeddedInstrumentIdentifier? InstrumentIdentifier { get; set; }
}
