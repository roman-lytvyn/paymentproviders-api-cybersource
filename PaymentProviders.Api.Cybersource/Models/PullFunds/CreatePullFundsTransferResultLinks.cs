using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsTransferResultLinks
{
    [JsonProperty("self")]
    public Self? Self { get; set; }

    [JsonProperty("reversal")]
    public Self? Reversal { get; set; }

    [JsonProperty("refund")]
    public Self? Refund { get; set; }

    [JsonProperty("customer")]
    public Self? Customer { get; set; }

    [JsonProperty("paymentInstrument")]
    public Self? PaymentInstrument { get; set; }

    [JsonProperty("instrumentIdentifier")]
    public Self? InstrumentIdentifier { get; set; }
}
