using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class InstrumentIdentifierMetadata
{
    [JsonProperty("creator")]
    public string? Creator { get; set; }
}
