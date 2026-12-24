using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CheckPayerAuthEnrollmentOrderInformationLineItems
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

    [JsonProperty("productDescription")]
    public string? ProductDescription { get; set; }

    [JsonProperty("productName")]
    public string? ProductName { get; set; }

    [JsonProperty("passenger")]
    public Passenger? Passenger { get; set; }

    [JsonProperty("shippingDestinationTypes")]
    public string? ShippingDestinationTypes { get; set; }

    [JsonProperty("taxAmount")]
    public string? TaxAmount { get; set; }

    [JsonProperty("shippingAddress1")]
    public string? ShippingAddress1 { get; set; }

    [JsonProperty("shippingAddress2")]
    public string? ShippingAddress2 { get; set; }

    [JsonProperty("shippingCity")]
    public string? ShippingCity { get; set; }

    [JsonProperty("shippingCountryCode")]
    public string? ShippingCountryCode { get; set; }

    [JsonProperty("shippingFirstName")]
    public string? ShippingFirstName { get; set; }

    [JsonProperty("shippingLastName")]
    public string? ShippingLastName { get; set; }

    [JsonProperty("shippingMiddleName")]
    public string? ShippingMiddleName { get; set; }

    [JsonProperty("shippingPhone")]
    public long? ShippingPhone { get; set; }

    [JsonProperty("shippingPostalCode")]
    public long? ShippingPostalCode { get; set; }

    [JsonProperty("shippingState")]
    public string? ShippingState { get; set; }
}
