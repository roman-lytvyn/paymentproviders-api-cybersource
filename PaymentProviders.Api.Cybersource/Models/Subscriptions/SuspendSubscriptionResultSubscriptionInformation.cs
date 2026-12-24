using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SuspendSubscriptionResultSubscriptionInformation
{
    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }
}
