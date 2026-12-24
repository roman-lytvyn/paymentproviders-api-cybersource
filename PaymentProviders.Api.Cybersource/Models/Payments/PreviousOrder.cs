using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PreviousOrder
{
    [JsonProperty("date")]
    public string? Date { get; set; }
}
