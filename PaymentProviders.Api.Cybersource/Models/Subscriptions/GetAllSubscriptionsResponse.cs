using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetAllSubscriptionsResponse
{
    [JsonProperty("_links")]
    public GetPlansResultLinks? Links { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("totalCount")]
    public long? TotalCount { get; set; }

    [JsonProperty("subscriptions")]
    public List<Subscriptions>? Subscriptions { get; set; }
}
