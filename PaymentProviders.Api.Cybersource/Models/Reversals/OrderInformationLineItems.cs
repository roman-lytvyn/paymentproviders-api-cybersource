using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OrderInformationLineItems
{
    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    [JsonProperty("unitPrice")]
    public string? UnitPrice { get; set; }
}
