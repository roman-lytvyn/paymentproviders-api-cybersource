using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class UnscheduledPaymentInformation
{
    [JsonProperty("type")]
    public string? Type { get; set; }
}
