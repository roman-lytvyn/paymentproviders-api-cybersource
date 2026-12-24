using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetInstrumentIdentifierPaymentInstrumentsListResultEmbedded
{
    [JsonProperty("paymentInstruments")]
    public List<EmbeddedPaymentInstruments>? PaymentInstruments { get; set; }
}
