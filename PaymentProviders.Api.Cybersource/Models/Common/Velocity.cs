using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Velocity
{
    [JsonProperty("morphing")]
    public List<Morphing>? Morphing { get; set; }

    [JsonProperty("address")]
    public List<string>? Address { get; set; }
}
