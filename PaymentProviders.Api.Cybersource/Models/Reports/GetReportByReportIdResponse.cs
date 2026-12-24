using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetReportByReportIdResponse
{
    [JsonProperty("organizationId")]
    public string? OrganizationId { get; set; }

    [JsonProperty("reportId")]
    public string? ReportId { get; set; }

    [JsonProperty("reportDefinitionId")]
    public string? ReportDefinitionId { get; set; }

    [JsonProperty("reportName")]
    public string? ReportName { get; set; }

    [JsonProperty("reportMimeType")]
    public string? ReportMimeType { get; set; }

    [JsonProperty("reportFrequency")]
    public string? ReportFrequency { get; set; }

    [JsonProperty("reportFields")]
    public List<string>? ReportFields { get; set; }

    [JsonProperty("reportStatus")]
    public string? ReportStatus { get; set; }

    [JsonProperty("reportStartTime")]
    public string? ReportStartTime { get; set; }

    [JsonProperty("reportEndTime")]
    public string? ReportEndTime { get; set; }

    [JsonProperty("timezone")]
    public string? Timezone { get; set; }

    [JsonProperty("reportFilters")]
    public Dictionary<string, List<string>>? ReportFilters { get; set; }

    [JsonProperty("reportPreferences")]
    public ReportPreferences? ReportPreferences { get; set; }

    [JsonProperty("groupId")]
    public string? GroupId { get; set; }
}
