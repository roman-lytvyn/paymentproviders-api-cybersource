using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSubscriptionRequest2
{
    [JsonProperty("organizationId")]
    public string? OrganizationId { get; set; }

    [JsonProperty("reportDefinitionName")]
    public string? ReportDefinitionName { get; set; }

    [JsonProperty("reportFields")]
    public List<string>? ReportFields { get; set; }

    [JsonProperty("reportMimeType")]
    public string? ReportMimeType { get; set; }

    [JsonProperty("reportFrequency")]
    public string? ReportFrequency { get; set; }

    [JsonProperty("reportInterval")]
    public string? ReportInterval { get; set; }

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

    [JsonProperty("groupName")]
    public string? GroupName { get; set; }
}
