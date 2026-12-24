using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class DefaultSettings
{
    [JsonProperty("reportMimeType")]
    public string? ReportMimeType { get; set; }

    [JsonProperty("reportFrequency")]
    public string? ReportFrequency { get; set; }

    [JsonProperty("reportName")]
    public string? ReportName { get; set; }

    [JsonProperty("timezone")]
    public string? Timezone { get; set; }

    [JsonProperty("startTime")]
    public string? StartTime { get; set; }

    [JsonProperty("startDay")]
    public long? StartDay { get; set; }

    [JsonProperty("reportFilters")]
    public Dictionary<string, List<string>>? ReportFilters { get; set; }

    [JsonProperty("reportPreferences")]
    public ReportPreferences? ReportPreferences { get; set; }
}
