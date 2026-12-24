using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSessionRequestOrderInformationLineItems
{
    [JsonProperty("productSku")]
    public string? ProductSku { get; set; }

    [JsonProperty("productName")]
    public string? ProductName { get; set; }

    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    [JsonProperty("unitPrice")]
    public string? UnitPrice { get; set; }

    [JsonProperty("discountAmount")]
    public string? DiscountAmount { get; set; }

    [JsonProperty("discountRate")]
    public string? DiscountRate { get; set; }

    [JsonProperty("taxAmount")]
    public string? TaxAmount { get; set; }

    [JsonProperty("taxRate")]
    public string? TaxRate { get; set; }

    [JsonProperty("totalAmount")]
    public string? TotalAmount { get; set; }

    [JsonProperty("productCode")]
    public string? ProductCode { get; set; }

    [JsonProperty("productDescription")]
    public string? ProductDescription { get; set; }
}
