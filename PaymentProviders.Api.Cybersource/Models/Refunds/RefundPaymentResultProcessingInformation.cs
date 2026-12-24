using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefundPaymentResultProcessingInformation
{
    [JsonProperty("enhancedDataEnabled")]
    public bool? EnhancedDataEnabled { get; set; }

    [JsonProperty("fastRefund")]
    public bool? FastRefund { get; set; }
}
