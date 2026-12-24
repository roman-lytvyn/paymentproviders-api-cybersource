using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SubscriptionsIdPaymentsPutResponse
{
    [JsonProperty("_links")]
    public SubscriptionsIdPaymentsPutResultLinks? Links { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("billingCyclesToSkip")]
    public List<long>? BillingCyclesToSkip { get; set; }
}
