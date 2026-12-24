using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInstrumentBankAccount
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("number")]
    public string? Number { get; set; }

    [JsonProperty("routingNumber")]
    public string? RoutingNumber { get; set; }
}
