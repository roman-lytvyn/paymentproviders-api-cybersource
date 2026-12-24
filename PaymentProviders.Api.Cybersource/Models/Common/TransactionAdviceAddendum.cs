using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionAdviceAddendum
{
    [JsonProperty("data")]
    public string? Data { get; set; }
}
