using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RiskInformationScore
{
    [JsonProperty("factorCodes")]
    public List<string>? FactorCodes { get; set; }

    [JsonProperty("result")]
    public long? Result { get; set; }
}
