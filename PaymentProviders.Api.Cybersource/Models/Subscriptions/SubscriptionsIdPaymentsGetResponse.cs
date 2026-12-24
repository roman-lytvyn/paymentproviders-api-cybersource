using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SubscriptionsIdPaymentsGetResponse
{
    [JsonProperty("_links")]
    public SubscriptionsIdPaymentsGetResultLinks? Links { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("totalCount")]
    public long? TotalCount { get; set; }

    [JsonProperty("cyclesCompletedCount")]
    public CyclesCompletedCount? CyclesCompletedCount { get; set; }

    [JsonProperty("billingCyclesToSkip")]
    public List<long>? BillingCyclesToSkip { get; set; }

    [JsonProperty("subscriptionPayment")]
    public List<SubscriptionPayment>? SubscriptionPayment { get; set; }
}
