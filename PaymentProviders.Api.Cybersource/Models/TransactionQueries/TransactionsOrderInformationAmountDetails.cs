using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionsOrderInformationAmountDetails
{
    [JsonProperty("authorizedAmount")]
    public string? AuthorizedAmount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("exchangeRate")]
    public string? ExchangeRate { get; set; }

    [JsonProperty("totalAmount")]
    public string? TotalAmount { get; set; }

    [JsonProperty("settlementAmount")]
    public string? SettlementAmount { get; set; }
}
