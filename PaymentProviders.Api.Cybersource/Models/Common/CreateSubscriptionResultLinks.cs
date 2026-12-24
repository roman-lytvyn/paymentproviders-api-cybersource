using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSubscriptionResultLinks
{
    [JsonProperty("self")]
    public Self? Self { get; set; }

    [JsonProperty("update")]
    public Self? Update { get; set; }

    [JsonProperty("cancel")]
    public Self? Cancel { get; set; }

    [JsonProperty("suspend")]
    public Self? Suspend { get; set; }

    [JsonProperty("activate")]
    public Self? Activate { get; set; }
}
