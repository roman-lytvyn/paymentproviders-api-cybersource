using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInstruments
{
    [JsonProperty("href")]
    public string? Href { get; set; }
}
