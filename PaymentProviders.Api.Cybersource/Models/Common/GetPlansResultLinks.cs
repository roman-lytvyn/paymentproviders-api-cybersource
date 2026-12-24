using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetPlansResultLinks
{
    [JsonProperty("self")]
    public Self? Self { get; set; }

    [JsonProperty("next")]
    public Self? Next { get; set; }

    [JsonProperty("previous")]
    public Self? Previous { get; set; }
}
