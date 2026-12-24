using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefundAmountDetails
{
    [JsonProperty("refundAmount")]
    public string? RefundAmount { get; set; }

    [JsonProperty("creditAmount")]
    public string? CreditAmount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
