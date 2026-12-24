using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePushFundsTransferResultOrderInformationAmountDetails
{
    [JsonProperty("totalAmount")]
    public string? TotalAmount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("settlementAmount")]
    public string? SettlementAmount { get; set; }

    [JsonProperty("settlementCurrency")]
    public string? SettlementCurrency { get; set; }
}
