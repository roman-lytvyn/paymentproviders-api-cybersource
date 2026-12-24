using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ApplicationInformation
{
    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("reasonCode")]
    public string? ReasonCode { get; set; }

    [JsonProperty("rCode")]
    public string? RCode { get; set; }

    [JsonProperty("rFlag")]
    public string? RFlag { get; set; }

    [JsonProperty("applications")]
    public List<Applications>? Applications { get; set; }
}
