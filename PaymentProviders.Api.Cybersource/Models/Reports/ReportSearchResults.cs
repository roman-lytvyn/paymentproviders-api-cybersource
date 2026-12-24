using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ReportSearchResults
{
    [JsonProperty("_link")]
    public Link? Link { get; set; }

    [JsonProperty("reportDefinitionId")]
    public string? ReportDefinitionId { get; set; }

    [JsonProperty("reportName")]
    public string? ReportName { get; set; }

    [JsonProperty("reportMimeType")]
    public string? ReportMimeType { get; set; }

    [JsonProperty("reportFrequency")]
    public string? ReportFrequency { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("reportStartTime")]
    public string? ReportStartTime { get; set; }

    [JsonProperty("reportEndTime")]
    public string? ReportEndTime { get; set; }

    [JsonProperty("timezone")]
    public string? Timezone { get; set; }

    [JsonProperty("reportId")]
    public string? ReportId { get; set; }

    [JsonProperty("organizationId")]
    public string? OrganizationId { get; set; }

    [JsonProperty("queuedTime")]
    public string? QueuedTime { get; set; }

    [JsonProperty("reportGeneratingTime")]
    public string? ReportGeneratingTime { get; set; }

    [JsonProperty("reportCompletedTime")]
    public string? ReportCompletedTime { get; set; }

    [JsonProperty("subscriptionType")]
    public string? SubscriptionType { get; set; }

    [JsonProperty("groupId")]
    public string? GroupId { get; set; }
}
