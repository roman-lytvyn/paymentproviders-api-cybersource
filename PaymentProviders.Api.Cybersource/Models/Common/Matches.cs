using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Matches
{
    [JsonProperty("addresses")]
    public List<string>? Addresses { get; set; }

    [JsonProperty("sanctionList")]
    public string? SanctionList { get; set; }

    [JsonProperty("aliases")]
    public List<string>? Aliases { get; set; }

    [JsonProperty("programs")]
    public List<string>? Programs { get; set; }
}
