using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInstrument
{
    [JsonProperty("id")]
    public string? Id { get; set; }
}
