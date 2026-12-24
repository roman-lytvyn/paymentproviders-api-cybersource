using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Order
{
    [JsonProperty("totalAmount")]
    public string? TotalAmount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("subTotalAmount")]
    public string? SubTotalAmount { get; set; }

    [JsonProperty("handlingAmount")]
    public string? HandlingAmount { get; set; }

    [JsonProperty("shippingAmount")]
    public string? ShippingAmount { get; set; }

    [JsonProperty("shippingDiscountAmount")]
    public string? ShippingDiscountAmount { get; set; }

    [JsonProperty("taxAmount")]
    public string? TaxAmount { get; set; }

    [JsonProperty("insuranceAmount")]
    public string? InsuranceAmount { get; set; }

    [JsonProperty("giftWrapAmount")]
    public string? GiftWrapAmount { get; set; }
}
