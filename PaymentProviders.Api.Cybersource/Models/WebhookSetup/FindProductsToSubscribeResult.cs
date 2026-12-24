using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class FindProductsToSubscribeResult
{
    [JsonProperty("productId")]
    public string? ProductId { get; set; }

    [JsonProperty("productName")]
    public string? ProductName { get; set; }

    [JsonProperty("eventTypes")]
    public List<EventTypes>? EventTypes { get; set; }
}
