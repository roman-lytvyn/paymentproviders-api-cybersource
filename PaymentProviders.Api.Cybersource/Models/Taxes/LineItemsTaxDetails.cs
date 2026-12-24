using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class LineItemsTaxDetails
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("amount")]
    public string? Amount { get; set; }
}
