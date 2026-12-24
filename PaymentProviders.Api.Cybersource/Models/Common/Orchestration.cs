using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Orchestration
{
    [JsonProperty("infoCodes")]
    public List<string>? InfoCodes { get; set; }
}
