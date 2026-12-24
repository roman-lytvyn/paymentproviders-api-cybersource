using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CapturePaymentResultProcessingInformation
{
    [JsonProperty("enhancedDataEnabled")]
    public bool? EnhancedDataEnabled { get; set; }
}
