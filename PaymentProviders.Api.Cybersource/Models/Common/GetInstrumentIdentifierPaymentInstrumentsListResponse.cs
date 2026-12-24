using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetInstrumentIdentifierPaymentInstrumentsListResponse
{
    [JsonProperty("_links")]
    public GetInstrumentIdentifierPaymentInstrumentsListResultLinks? Links { get; set; }

    [JsonProperty("offset")]
    public long? Offset { get; set; }

    [JsonProperty("limit")]
    public long? Limit { get; set; }

    [JsonProperty("count")]
    public long? Count { get; set; }

    [JsonProperty("total")]
    public long? Total { get; set; }

    [JsonProperty("_embedded")]
    public GetInstrumentIdentifierPaymentInstrumentsListResultEmbedded? Embedded { get; set; }
}
