using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderOrderInformationLineItems
{
    [JsonProperty("productName")]
    public string? ProductName { get; set; }

    [JsonProperty("productDescription")]
    public string? ProductDescription { get; set; }

    [JsonProperty("productSku")]
    public string? ProductSku { get; set; }

    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    [JsonProperty("typeOfSupply")]
    public string? TypeOfSupply { get; set; }

    [JsonProperty("unitPrice")]
    public string? UnitPrice { get; set; }

    [JsonProperty("totalAmount")]
    public string? TotalAmount { get; set; }

    [JsonProperty("taxAmount")]
    public string? TaxAmount { get; set; }

    [JsonProperty("shippingPreference")]
    public string? ShippingPreference { get; set; }
}
