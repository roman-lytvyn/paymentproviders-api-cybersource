using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PostTokenizedCardDeleteRequest
{
    [JsonProperty("reason")]
    public Reason? Reason { get; set; }
}
