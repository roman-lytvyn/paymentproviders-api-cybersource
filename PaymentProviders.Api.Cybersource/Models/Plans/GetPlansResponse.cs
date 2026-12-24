using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetPlansResponse
{
    [JsonProperty("_links")]
    public GetPlansResultLinks? Links { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("totalCount")]
    public long? TotalCount { get; set; }

    [JsonProperty("plans")]
    public List<Plans>? Plans { get; set; }
}
