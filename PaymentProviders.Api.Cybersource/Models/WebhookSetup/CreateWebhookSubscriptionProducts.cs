using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateWebhookSubscriptionProducts
{
    [JsonProperty("productId")]
    public string? ProductId { get; set; }

    [JsonProperty("eventTypes")]
    public List<string>? EventTypes { get; set; }
}
