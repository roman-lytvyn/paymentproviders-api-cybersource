using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Surcharge
{
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }
}
