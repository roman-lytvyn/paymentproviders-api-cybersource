using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class DefaultPaymentInstrumentMetadata
{
    [JsonProperty("creator")]
    public string? Creator { get; set; }
}
