using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class WatchlistScreeningInformation
{
    [JsonProperty("addressOperator")]
    public string? AddressOperator { get; set; }

    [JsonProperty("weights")]
    public Weights? Weights { get; set; }

    [JsonProperty("sanctionLists")]
    public List<string>? SanctionLists { get; set; }

    [JsonProperty("proceedOnMatch")]
    public bool? ProceedOnMatch { get; set; }
}
