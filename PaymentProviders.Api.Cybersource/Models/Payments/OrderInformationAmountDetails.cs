using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OrderInformationAmountDetails
{
    [JsonProperty("totalAmount")]
    public string? TotalAmount { get; set; }

    [JsonProperty("authorizedAmount")]
    public string? AuthorizedAmount { get; set; }

    [JsonProperty("cashbackAmount")]
    public string? CashbackAmount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("settlementAmount")]
    public string? SettlementAmount { get; set; }

    [JsonProperty("settlementCurrency")]
    public string? SettlementCurrency { get; set; }

    [JsonProperty("originalAmount")]
    public string? OriginalAmount { get; set; }

    [JsonProperty("originalCurrency")]
    public string? OriginalCurrency { get; set; }

    [JsonProperty("processorTransactionFee")]
    public string? ProcessorTransactionFee { get; set; }

    [JsonProperty("exchangeRate")]
    public string? ExchangeRate { get; set; }

    [JsonProperty("foreignCurrency")]
    public string? ForeignCurrency { get; set; }

    [JsonProperty("foreignAmount")]
    public string? ForeignAmount { get; set; }

    [JsonProperty("discountAmount")]
    public string? DiscountAmount { get; set; }
}
