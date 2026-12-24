using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetAllSubscriptionsResponse2
{
    [JsonProperty("subscriptions")]
    public List<GetAllSubscriptionsResultSubscriptions>? Subscriptions { get; set; }
}
