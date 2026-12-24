using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TokenizeProcessingInformation
{
    [JsonProperty("actionList")]
    public List<string>? ActionList { get; set; }

    [JsonProperty("actionTokenTypes")]
    public List<string>? ActionTokenTypes { get; set; }
}
