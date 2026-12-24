using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderOrderInformationAmountDetails
{
    [JsonProperty("totalAmount")]
    public string? TotalAmount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("discountAmount")]
    public string? DiscountAmount { get; set; }

    [JsonProperty("shippingAmount")]
    public string? ShippingAmount { get; set; }

    [JsonProperty("shippingDiscountAmount")]
    public string? ShippingDiscountAmount { get; set; }

    [JsonProperty("taxAmount")]
    public string? TaxAmount { get; set; }

    [JsonProperty("insuranceAmount")]
    public string? InsuranceAmount { get; set; }

    [JsonProperty("dutyAmount")]
    public string? DutyAmount { get; set; }
}
