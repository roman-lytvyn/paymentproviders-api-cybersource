using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Balances
{
    [JsonProperty("accountType")]
    public string? AccountType { get; set; }

    [JsonProperty("amount")]
    public string? Amount { get; set; }

    [JsonProperty("amountType")]
    public string? AmountType { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }
}
