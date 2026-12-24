using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class VerifyCustomerAddressOrderInformationLineItems
{
    [JsonProperty("unitPrice")]
    public string? UnitPrice { get; set; }

    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    [JsonProperty("productSKU")]
    public string? ProductSKU { get; set; }

    [JsonProperty("productRisk")]
    public string? ProductRisk { get; set; }

    [JsonProperty("productName")]
    public string? ProductName { get; set; }

    [JsonProperty("productCode")]
    public string? ProductCode { get; set; }
}
