using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePaymentLinkOrderInformationLineItems
{
    [JsonProperty("productSku")]
    public string? ProductSku { get; set; }

    [JsonProperty("productName")]
    public string? ProductName { get; set; }

    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    [JsonProperty("unitPrice")]
    public string? UnitPrice { get; set; }

    [JsonProperty("productDescription")]
    public string? ProductDescription { get; set; }

    [JsonProperty("discountAmount")]
    public string? DiscountAmount { get; set; }

    [JsonProperty("discountPercent")]
    public string? DiscountPercent { get; set; }

    [JsonProperty("taxAmount")]
    public string? TaxAmount { get; set; }

    [JsonProperty("taxRate")]
    public string? TaxRate { get; set; }

    [JsonProperty("totalAmount")]
    public string? TotalAmount { get; set; }
}
