using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefundPaymentResultOrderInformationAmountDetails
{
    [JsonProperty("cashbackAmount")]
    public string? CashbackAmount { get; set; }

    [JsonProperty("settlementAmount")]
    public string? SettlementAmount { get; set; }

    [JsonProperty("settlementCurrency")]
    public string? SettlementCurrency { get; set; }

    [JsonProperty("exchangeRate")]
    public string? ExchangeRate { get; set; }

    [JsonProperty("foreignAmount")]
    public string? ForeignAmount { get; set; }

    [JsonProperty("foreignCurrency")]
    public string? ForeignCurrency { get; set; }
}
