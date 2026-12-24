using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AmountDetails
{
    [JsonProperty("refundBalance")]
    public string? RefundBalance { get; set; }

    [JsonProperty("giftWrapAmount")]
    public string? GiftWrapAmount { get; set; }

    [JsonProperty("invoiceAmount")]
    public string? InvoiceAmount { get; set; }

    [JsonProperty("totalAmount")]
    public string? TotalAmount { get; set; }

    [JsonProperty("subTotalAmount")]
    public string? SubTotalAmount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("discountAmount")]
    public string? DiscountAmount { get; set; }

    [JsonProperty("dutyAmount")]
    public string? DutyAmount { get; set; }

    [JsonProperty("gratuityAmount")]
    public string? GratuityAmount { get; set; }

    [JsonProperty("taxAmount")]
    public string? TaxAmount { get; set; }

    [JsonProperty("nationalTaxIncluded")]
    public string? NationalTaxIncluded { get; set; }

    [JsonProperty("taxAppliedAfterDiscount")]
    public string? TaxAppliedAfterDiscount { get; set; }

    [JsonProperty("taxAppliedLevel")]
    public string? TaxAppliedLevel { get; set; }

    [JsonProperty("taxTypeCode")]
    public string? TaxTypeCode { get; set; }

    [JsonProperty("freightAmount")]
    public string? FreightAmount { get; set; }

    [JsonProperty("foreignAmount")]
    public string? ForeignAmount { get; set; }

    [JsonProperty("foreignCurrency")]
    public string? ForeignCurrency { get; set; }

    [JsonProperty("exchangeRate")]
    public string? ExchangeRate { get; set; }

    [JsonProperty("exchangeRateTimeStamp")]
    public string? ExchangeRateTimeStamp { get; set; }

    [JsonProperty("surcharge")]
    public Surcharge? Surcharge { get; set; }

    [JsonProperty("settlementAmount")]
    public string? SettlementAmount { get; set; }

    [JsonProperty("settlementCurrency")]
    public string? SettlementCurrency { get; set; }

    [JsonProperty("amexAdditionalAmounts")]
    public List<AmexAdditionalAmounts>? AmexAdditionalAmounts { get; set; }

    [JsonProperty("taxDetails")]
    public List<TaxDetails>? TaxDetails { get; set; }

    [JsonProperty("serviceFeeAmount")]
    public string? ServiceFeeAmount { get; set; }

    [JsonProperty("originalAmount")]
    public string? OriginalAmount { get; set; }

    [JsonProperty("originalCurrency")]
    public string? OriginalCurrency { get; set; }

    [JsonProperty("cashbackAmount")]
    public string? CashbackAmount { get; set; }

    [JsonProperty("currencyConversion")]
    public CurrencyConversion? CurrencyConversion { get; set; }

    [JsonProperty("oct-surcharge")]
    public OctSurcharge? OctSurcharge { get; set; }

    [JsonProperty("order")]
    public Order? Order { get; set; }

    [JsonProperty("anticipatedAmount")]
    public string? AnticipatedAmount { get; set; }
}
