using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OctSurcharge
{
    [JsonProperty("amount")]
    public string? Amount { get; set; }
}
