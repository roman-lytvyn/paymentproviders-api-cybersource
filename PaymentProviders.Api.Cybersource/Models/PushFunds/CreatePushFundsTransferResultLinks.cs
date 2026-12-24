using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePushFundsTransferResultLinks
{
    [JsonProperty("self")]
    public Self? Self { get; set; }

    [JsonProperty("customer")]
    public Self? Customer { get; set; }

    [JsonProperty("paymentInstrument")]
    public Self? PaymentInstrument { get; set; }

    [JsonProperty("instrumentIdentifier")]
    public Self? InstrumentIdentifier { get; set; }
}
