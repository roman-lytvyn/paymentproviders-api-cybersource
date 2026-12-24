using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetAllSubscriptionsResultEmbedded
{
    [JsonProperty("Subscriptions")]
    public List<GetAllSubscriptionsResultSubscriptions>? Subscriptions { get; set; }
}
