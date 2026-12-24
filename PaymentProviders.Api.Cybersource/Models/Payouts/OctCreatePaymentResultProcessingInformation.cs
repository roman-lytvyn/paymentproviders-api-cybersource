using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OctCreatePaymentResultProcessingInformation
{
    [JsonProperty("purchaseOptions")]
    public OctCreatePaymentProcessingInformationPurchaseOptions? PurchaseOptions { get; set; }
}
