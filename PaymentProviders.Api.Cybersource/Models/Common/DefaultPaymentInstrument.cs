using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class DefaultPaymentInstrument
{
    [JsonProperty("id")]
    public string? Id { get; set; }
}
