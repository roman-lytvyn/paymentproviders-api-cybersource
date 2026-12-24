using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInformationInstrumentIdentifier
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("state")]
    public string? State { get; set; }
}
