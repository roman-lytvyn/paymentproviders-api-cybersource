using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SubscriptionBillingOptions
{
    [JsonProperty("applyTo")]
    public string? ApplyTo { get; set; }
}
