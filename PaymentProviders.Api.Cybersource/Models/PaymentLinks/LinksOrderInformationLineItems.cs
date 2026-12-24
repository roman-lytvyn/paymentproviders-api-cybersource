using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class LinksOrderInformationLineItems
{
    [JsonProperty("productName")]
    public string? ProductName { get; set; }

    [JsonProperty("unitPrice")]
    public string? UnitPrice { get; set; }

    [JsonProperty("productDescription")]
    public string? ProductDescription { get; set; }
}
