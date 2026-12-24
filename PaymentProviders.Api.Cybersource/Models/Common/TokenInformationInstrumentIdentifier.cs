using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TokenInformationInstrumentIdentifier
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("state")]
    public string? State { get; set; }
}
