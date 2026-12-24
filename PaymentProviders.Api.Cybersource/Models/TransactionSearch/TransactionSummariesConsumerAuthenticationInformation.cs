using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionSummariesConsumerAuthenticationInformation
{
    [JsonProperty("xid")]
    public string? Xid { get; set; }

    [JsonProperty("transactionId")]
    public string? TransactionId { get; set; }

    [JsonProperty("eciRaw")]
    public string? EciRaw { get; set; }
}
