using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetAllSubscriptionsResultSubscriptions
{
    [JsonProperty("organizationId")]
    public string? OrganizationId { get; set; }

    [JsonProperty("reportDefinitionId")]
    public string? ReportDefinitionId { get; set; }

    [JsonProperty("reportDefinitionName")]
    public string? ReportDefinitionName { get; set; }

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

    [JsonProperty("reportFields")]
    public List<string>? ReportFields { get; set; }

    [JsonProperty("reportFilters")]
    public Dictionary<string, List<string>>? ReportFilters { get; set; }

    [JsonProperty("reportPreferences")]
    public ReportPreferences? ReportPreferences { get; set; }

    [JsonProperty("groupId")]
    public string? GroupId { get; set; }
}
