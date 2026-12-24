using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class WatchList
{
    [JsonProperty("matches")]
    public List<Matches>? Matches { get; set; }
}
