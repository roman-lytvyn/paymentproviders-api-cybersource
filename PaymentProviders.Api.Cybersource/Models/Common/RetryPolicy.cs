using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RetryPolicy
{
    [JsonProperty("algorithm")]
    public string? Algorithm { get; set; }

    [JsonProperty("firstRetry")]
    public long? FirstRetry { get; set; }

    [JsonProperty("interval")]
    public long? Interval { get; set; }

    [JsonProperty("numberOfRetries")]
    public long? NumberOfRetries { get; set; }

    [JsonProperty("deactivateFlag")]
    public string? DeactivateFlag { get; set; }

    [JsonProperty("repeatSequenceCount")]
    public long? RepeatSequenceCount { get; set; }

    [JsonProperty("repeatSequenceWaitTime")]
    public long? RepeatSequenceWaitTime { get; set; }

    [JsonProperty("additionalAttributes")]
    public List<Dictionary<string, string>>? AdditionalAttributes { get; set; }
}
