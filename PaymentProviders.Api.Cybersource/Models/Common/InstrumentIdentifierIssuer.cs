using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class InstrumentIdentifierIssuer
{
    [JsonProperty("paymentAccountReference")]
    public string? PaymentAccountReference { get; set; }
}
