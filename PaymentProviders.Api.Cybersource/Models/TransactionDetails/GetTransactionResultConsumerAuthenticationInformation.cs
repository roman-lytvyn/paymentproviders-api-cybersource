using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultConsumerAuthenticationInformation
{
    [JsonProperty("eciRaw")]
    public string? EciRaw { get; set; }

    [JsonProperty("cavv")]
    public string? Cavv { get; set; }

    [JsonProperty("xid")]
    public string? Xid { get; set; }

    [JsonProperty("transactionId")]
    public string? TransactionId { get; set; }

    [JsonProperty("strongAuthentication")]
    public GetTransactionResultConsumerAuthenticationInformationStrongAuthentication? StrongAuthentication { get; set; }
}
