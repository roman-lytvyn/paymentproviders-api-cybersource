using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateReportRequest
{
    [JsonProperty("organizationId")]
    public string? OrganizationId { get; set; }

    [JsonProperty("reportDefinitionName")]
    public string? ReportDefinitionName { get; set; }

    [JsonProperty("reportFields")]
    public List<string>? ReportFields { get; set; }

    [JsonProperty("reportMimeType")]
    public string? ReportMimeType { get; set; }

    [JsonProperty("reportName")]
    public string? ReportName { get; set; }

    [JsonProperty("timezone")]
    public string? Timezone { get; set; }

    [JsonProperty("reportStartTime")]
    public string? ReportStartTime { get; set; }

    [JsonProperty("reportEndTime")]
    public string? ReportEndTime { get; set; }

    [JsonProperty("reportFilters")]
    public ReportFilters? ReportFilters { get; set; }

    [JsonProperty("reportPreferences")]
    public ReportPreferences? ReportPreferences { get; set; }

    [JsonProperty("groupName")]
    public string? GroupName { get; set; }
}
