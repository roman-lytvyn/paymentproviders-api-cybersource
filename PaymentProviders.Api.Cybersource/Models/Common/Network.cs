using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Network
{
    [JsonProperty("economicallyRelatedTxnId")]
    public string? EconomicallyRelatedTxnId { get; set; }
}
