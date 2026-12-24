using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionSummariesErrorInformation
{
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
