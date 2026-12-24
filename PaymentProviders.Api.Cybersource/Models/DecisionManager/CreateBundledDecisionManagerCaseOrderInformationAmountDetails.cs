using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCaseOrderInformationAmountDetails
{
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("discountAmount")]
    public string? DiscountAmount { get; set; }

    [JsonProperty("totalAmount")]
    public string? TotalAmount { get; set; }
}
