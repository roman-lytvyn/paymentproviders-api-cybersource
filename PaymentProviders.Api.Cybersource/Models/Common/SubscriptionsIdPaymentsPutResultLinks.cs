using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SubscriptionsIdPaymentsPutResultLinks
{
    [JsonProperty("self")]
    public Self? Self { get; set; }

    [JsonProperty("update")]
    public Self? Update { get; set; }
}
