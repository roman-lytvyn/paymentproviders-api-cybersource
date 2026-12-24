using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateInvoiceResultOrderInformationAmountDetails
{
    [JsonProperty("totalAmount")]
    public string? TotalAmount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("balanceAmount")]
    public string? BalanceAmount { get; set; }

    [JsonProperty("discountAmount")]
    public string? DiscountAmount { get; set; }

    [JsonProperty("discountPercent")]
    public string? DiscountPercent { get; set; }

    [JsonProperty("subAmount")]
    public string? SubAmount { get; set; }

    [JsonProperty("minimumPartialAmount")]
    public string? MinimumPartialAmount { get; set; }

    [JsonProperty("taxDetails")]
    public AmountDetailsTaxDetails? TaxDetails { get; set; }

    [JsonProperty("freight")]
    public Freight? Freight { get; set; }
}
