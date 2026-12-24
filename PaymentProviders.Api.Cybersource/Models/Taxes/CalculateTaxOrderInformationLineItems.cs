using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CalculateTaxOrderInformationLineItems
{
    [JsonProperty("productSKU")]
    public string? ProductSKU { get; set; }

    [JsonProperty("productCode")]
    public string? ProductCode { get; set; }

    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    [JsonProperty("productName")]
    public string? ProductName { get; set; }

    [JsonProperty("unitPrice")]
    public string? UnitPrice { get; set; }

    [JsonProperty("taxAmount")]
    public string? TaxAmount { get; set; }

    [JsonProperty("orderAcceptance")]
    public OrderAcceptance? OrderAcceptance { get; set; }

    [JsonProperty("orderOrigin")]
    public OrderOrigin? OrderOrigin { get; set; }

    [JsonProperty("shipFromCountry")]
    public string? ShipFromCountry { get; set; }

    [JsonProperty("shipFromAdministrativeArea")]
    public string? ShipFromAdministrativeArea { get; set; }

    [JsonProperty("shipFromLocality")]
    public string? ShipFromLocality { get; set; }

    [JsonProperty("shipFromPostalCode")]
    public string? ShipFromPostalCode { get; set; }

    [JsonProperty("buyerVatRegistrationNumber")]
    public string? BuyerVatRegistrationNumber { get; set; }

    [JsonProperty("sellerVatRegistrationNumber")]
    public string? SellerVatRegistrationNumber { get; set; }
}
