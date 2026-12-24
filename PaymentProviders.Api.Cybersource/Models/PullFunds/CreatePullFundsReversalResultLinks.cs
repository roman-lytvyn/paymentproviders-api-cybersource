using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsReversalResultLinks
{
    [JsonProperty("self")]
    public Self? Self { get; set; }
}
