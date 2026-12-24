using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSessionRequestOrderInformationAmountDetails
{
    [JsonProperty("totalAmount")]
    public string? TotalAmount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("discountAmount")]
    public string? DiscountAmount { get; set; }

    [JsonProperty("taxAmount")]
    public string? TaxAmount { get; set; }

    [JsonProperty("dutyAmount")]
    public string? DutyAmount { get; set; }

    [JsonProperty("exchangeRate")]
    public string? ExchangeRate { get; set; }

    [JsonProperty("exchangeRateTimeStamp")]
    public string? ExchangeRateTimeStamp { get; set; }

    [JsonProperty("settlementCurrency")]
    public string? SettlementCurrency { get; set; }

    [JsonProperty("invoiceAmount")]
    public string? InvoiceAmount { get; set; }

    [JsonProperty("giftwrapAmount")]
    public string? GiftwrapAmount { get; set; }

    [JsonProperty("handlingAmount")]
    public string? HandlingAmount { get; set; }

    [JsonProperty("shippingAmount")]
    public string? ShippingAmount { get; set; }

    [JsonProperty("shippingDiscountAmount")]
    public string? ShippingDiscountAmount { get; set; }

    [JsonProperty("insuranceAmount")]
    public string? InsuranceAmount { get; set; }
}
