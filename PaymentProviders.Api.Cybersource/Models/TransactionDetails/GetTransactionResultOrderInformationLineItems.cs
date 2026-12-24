using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultOrderInformationLineItems
{
    [JsonProperty("productCode")]
    public string? ProductCode { get; set; }

    [JsonProperty("productName")]
    public string? ProductName { get; set; }

    [JsonProperty("productSku")]
    public string? ProductSku { get; set; }

    [JsonProperty("taxAmount")]
    public string? TaxAmount { get; set; }

    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    [JsonProperty("unitPrice")]
    public string? UnitPrice { get; set; }

    [JsonProperty("fulfillmentType")]
    public string? FulfillmentType { get; set; }
}
