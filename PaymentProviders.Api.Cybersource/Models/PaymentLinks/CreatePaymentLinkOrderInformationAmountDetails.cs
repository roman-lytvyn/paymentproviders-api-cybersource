using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePaymentLinkOrderInformationAmountDetails
{
    [JsonProperty("totalAmount")]
    public string? TotalAmount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("maxAmount")]
    public string? MaxAmount { get; set; }

    [JsonProperty("minAmount")]
    public string? MinAmount { get; set; }
}
