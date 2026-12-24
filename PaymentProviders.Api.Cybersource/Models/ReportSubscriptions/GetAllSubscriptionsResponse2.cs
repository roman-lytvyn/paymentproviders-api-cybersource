using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetAllSubscriptionsResponse2
{
    [JsonProperty("_embedded")]
    public GetAllSubscriptionsResultEmbedded? Embedded { get; set; }
}
