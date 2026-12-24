using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class LineItems
{
    [JsonProperty("productCode")]
    public string? ProductCode { get; set; }

    [JsonProperty("productName")]
    public string? ProductName { get; set; }

    [JsonProperty("productSku")]
    public string? ProductSku { get; set; }

    [JsonProperty("quantity")]
    public long? Quantity { get; set; }

    [JsonProperty("unitPrice")]
    public string? UnitPrice { get; set; }

    [JsonProperty("unitOfMeasure")]
    public string? UnitOfMeasure { get; set; }

    [JsonProperty("totalAmount")]
    public string? TotalAmount { get; set; }

    [JsonProperty("taxAmount")]
    public string? TaxAmount { get; set; }

    [JsonProperty("taxRate")]
    public string? TaxRate { get; set; }

    [JsonProperty("taxAppliedAfterDiscount")]
    public string? TaxAppliedAfterDiscount { get; set; }

    [JsonProperty("taxStatusIndicator")]
    public string? TaxStatusIndicator { get; set; }

    [JsonProperty("taxTypeCode")]
    public string? TaxTypeCode { get; set; }

    [JsonProperty("amountIncludesTax")]
    public bool? AmountIncludesTax { get; set; }

    [JsonProperty("typeOfSupply")]
    public string? TypeOfSupply { get; set; }

    [JsonProperty("commodityCode")]
    public string? CommodityCode { get; set; }

    [JsonProperty("discountAmount")]
    public string? DiscountAmount { get; set; }

    [JsonProperty("discountApplied")]
    public bool? DiscountApplied { get; set; }

    [JsonProperty("discountRate")]
    public string? DiscountRate { get; set; }

    [JsonProperty("invoiceNumber")]
    public string? InvoiceNumber { get; set; }

    [JsonProperty("taxDetails")]
    public List<TaxDetails>? TaxDetails { get; set; }

    [JsonProperty("fulfillmentType")]
    public string? FulfillmentType { get; set; }

    [JsonProperty("weight")]
    public string? Weight { get; set; }

    [JsonProperty("weightIdentifier")]
    public string? WeightIdentifier { get; set; }

    [JsonProperty("weightUnit")]
    public string? WeightUnit { get; set; }

    [JsonProperty("referenceDataCode")]
    public string? ReferenceDataCode { get; set; }

    [JsonProperty("referenceDataNumber")]
    public string? ReferenceDataNumber { get; set; }

    [JsonProperty("unitTaxAmount")]
    public string? UnitTaxAmount { get; set; }

    [JsonProperty("measurement")]
    public string? Measurement { get; set; }

    [JsonProperty("productDescription")]
    public string? ProductDescription { get; set; }

    [JsonProperty("giftCardCurrency")]
    public long? GiftCardCurrency { get; set; }

    [JsonProperty("shippingDestinationTypes")]
    public string? ShippingDestinationTypes { get; set; }

    [JsonProperty("gift")]
    public bool? Gift { get; set; }

    [JsonProperty("passenger")]
    public Passenger? Passenger { get; set; }

    [JsonProperty("allowedExportCountries")]
    public List<string>? AllowedExportCountries { get; set; }

    [JsonProperty("restrictedExportCountries")]
    public List<string>? RestrictedExportCountries { get; set; }

    [JsonProperty("productType")]
    public string? ProductType { get; set; }
}
