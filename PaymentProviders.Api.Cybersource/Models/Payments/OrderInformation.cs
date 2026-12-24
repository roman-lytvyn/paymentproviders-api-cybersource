using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OrderInformation
{
    [JsonProperty("extensionDays")]
    public string? ExtensionDays { get; set; }

    [JsonProperty("amountDetails")]
    public AmountDetails? AmountDetails { get; set; }

    [JsonProperty("billTo")]
    public BillTo? BillTo { get; set; }

    [JsonProperty("shipTo")]
    public ShipTo? ShipTo { get; set; }

    [JsonProperty("lineItems")]
    public List<LineItems>? LineItems { get; set; }

    [JsonProperty("invoiceDetails")]
    public InvoiceDetails? InvoiceDetails { get; set; }

    [JsonProperty("vouchers")]
    public List<Vouchers>? Vouchers { get; set; }

    [JsonProperty("shippingDetails")]
    public ShippingDetails? ShippingDetails { get; set; }

    [JsonProperty("digitalCurrency")]
    public DigitalCurrency? DigitalCurrency { get; set; }

    [JsonProperty("returnsAccepted")]
    public bool? ReturnsAccepted { get; set; }

    [JsonProperty("isCryptocurrencyPurchase")]
    public string? IsCryptocurrencyPurchase { get; set; }

    [JsonProperty("cutoffDateTime")]
    public string? CutoffDateTime { get; set; }

    [JsonProperty("preOrder")]
    public string? PreOrder { get; set; }

    [JsonProperty("preOrderDate")]
    public string? PreOrderDate { get; set; }

    [JsonProperty("reordered")]
    public bool? Reordered { get; set; }

    [JsonProperty("totalOffersCount")]
    public string? TotalOffersCount { get; set; }
}
