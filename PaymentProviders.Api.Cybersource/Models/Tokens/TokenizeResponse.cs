using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TokenizeResponse
{
    [JsonProperty("responses")]
    public List<Responses>? Responses { get; set; }
}
