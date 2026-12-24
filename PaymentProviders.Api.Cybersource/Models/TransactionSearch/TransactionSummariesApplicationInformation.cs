using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionSummariesApplicationInformation
{
    [JsonProperty("reasonCode")]
    public string? ReasonCode { get; set; }

    [JsonProperty("rCode")]
    public string? RCode { get; set; }

    [JsonProperty("rFlag")]
    public string? RFlag { get; set; }

    [JsonProperty("applications")]
    public List<ApplicationInformationApplications>? Applications { get; set; }

    [JsonProperty("returnCode")]
    public long? ReturnCode { get; set; }
}
