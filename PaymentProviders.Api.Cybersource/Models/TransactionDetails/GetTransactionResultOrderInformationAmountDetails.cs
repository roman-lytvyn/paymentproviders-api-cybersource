using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultOrderInformationAmountDetails
{
    [JsonProperty("totalAmount")]
    public string? TotalAmount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("taxAmount")]
    public string? TaxAmount { get; set; }

    [JsonProperty("authorizedAmount")]
    public string? AuthorizedAmount { get; set; }

    [JsonProperty("settlementAmount")]
    public string? SettlementAmount { get; set; }

    [JsonProperty("settlementCurrency")]
    public string? SettlementCurrency { get; set; }

    [JsonProperty("refundBalance")]
    public string? RefundBalance { get; set; }

    [JsonProperty("surcharge")]
    public AmountDetailsSurcharge? Surcharge { get; set; }
}
