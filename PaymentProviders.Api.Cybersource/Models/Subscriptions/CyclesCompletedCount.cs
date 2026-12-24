using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CyclesCompletedCount
{
    [JsonProperty("paid")]
    public long? Paid { get; set; }
}
