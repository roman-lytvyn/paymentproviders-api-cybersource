using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class InstrumentIdentifierBankAccount
{
    [JsonProperty("number")]
    public string? Number { get; set; }

    [JsonProperty("routingNumber")]
    public string? RoutingNumber { get; set; }
}
