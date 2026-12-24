using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Transit
{
    [JsonProperty("airline")]
    public Airline? Airline { get; set; }
}
