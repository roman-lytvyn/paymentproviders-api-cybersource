using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class VoidAmountDetails
{
    [JsonProperty("voidAmount")]
    public string? VoidAmount { get; set; }

    [JsonProperty("originalTransactionAmount")]
    public string? OriginalTransactionAmount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
