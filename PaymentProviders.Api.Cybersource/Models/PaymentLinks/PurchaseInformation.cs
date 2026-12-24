using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PurchaseInformation
{
    [JsonProperty("purchaseNumber")]
    public string? PurchaseNumber { get; set; }

    [JsonProperty("paymentLink")]
    public string? PaymentLink { get; set; }
}
