using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetInstrumentIdentifierPaymentInstrumentsListResultLinks
{
    [JsonProperty("self")]
    public GetInstrumentIdentifierPaymentInstrumentsListResultLinksSelf? Self { get; set; }

    [JsonProperty("first")]
    public First? First { get; set; }

    [JsonProperty("prev")]
    public Prev? Prev { get; set; }

    [JsonProperty("next")]
    public Next? Next { get; set; }

    [JsonProperty("last")]
    public Last? Last { get; set; }
}
