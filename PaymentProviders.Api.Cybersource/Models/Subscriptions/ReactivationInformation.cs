using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ReactivationInformation
{
    [JsonProperty("missedPaymentsCount")]
    public string? MissedPaymentsCount { get; set; }

    [JsonProperty("missedPaymentsTotalAmount")]
    public string? MissedPaymentsTotalAmount { get; set; }
}
