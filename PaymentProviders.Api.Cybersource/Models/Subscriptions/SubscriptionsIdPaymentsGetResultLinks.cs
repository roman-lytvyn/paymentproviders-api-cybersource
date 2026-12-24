using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SubscriptionsIdPaymentsGetResultLinks
{
    [JsonProperty("self")]
    public Self? Self { get; set; }

    [JsonProperty("next")]
    public Self? Next { get; set; }

    [JsonProperty("prev")]
    public Self? Prev { get; set; }
}
