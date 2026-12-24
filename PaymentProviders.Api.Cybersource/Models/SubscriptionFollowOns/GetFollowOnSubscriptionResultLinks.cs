using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetFollowOnSubscriptionResultLinks
{
    [JsonProperty("self")]
    public Self? Self { get; set; }

    [JsonProperty("create")]
    public Self? Create { get; set; }
}
