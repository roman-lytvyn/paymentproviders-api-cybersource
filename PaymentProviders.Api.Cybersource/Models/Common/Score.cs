using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Score
{
    [JsonProperty("factorCodes")]
    public List<string>? FactorCodes { get; set; }

    [JsonProperty("modelUsed")]
    public string? ModelUsed { get; set; }

    [JsonProperty("result")]
    public string? Result { get; set; }
}
