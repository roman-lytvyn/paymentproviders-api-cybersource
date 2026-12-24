using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCaseOrderInformationLineItems
{
    [JsonProperty("totalAmount")]
    public string? TotalAmount { get; set; }

    [JsonProperty("unitPrice")]
    public string? UnitPrice { get; set; }

    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    [JsonProperty("giftCardCurrency")]
    public long? GiftCardCurrency { get; set; }

    [JsonProperty("productSKU")]
    public string? ProductSKU { get; set; }

    [JsonProperty("productRisk")]
    public string? ProductRisk { get; set; }

    [JsonProperty("productDescription")]
    public string? ProductDescription { get; set; }

    [JsonProperty("productName")]
    public string? ProductName { get; set; }

    [JsonProperty("productCode")]
    public string? ProductCode { get; set; }

    [JsonProperty("gift")]
    public bool? Gift { get; set; }

    [JsonProperty("distributorProductSku")]
    public string? DistributorProductSku { get; set; }

    [JsonProperty("productType")]
    public string? ProductType { get; set; }

    [JsonProperty("passenger")]
    public Passenger? Passenger { get; set; }

    [JsonProperty("shippingDestinationTypes")]
    public string? ShippingDestinationTypes { get; set; }

    [JsonProperty("taxAmount")]
    public string? TaxAmount { get; set; }

    [JsonProperty("allowedExportCountries")]
    public List<string>? AllowedExportCountries { get; set; }

    [JsonProperty("restrictedExportCountries")]
    public List<string>? RestrictedExportCountries { get; set; }
}
