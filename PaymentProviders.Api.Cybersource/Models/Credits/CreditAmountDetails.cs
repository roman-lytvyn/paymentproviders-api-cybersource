using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreditAmountDetails
{
    [JsonProperty("creditAmount")]
    public string? CreditAmount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
