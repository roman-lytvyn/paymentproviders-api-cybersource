using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateStandardOrClassicSubscriptionRequest
{
    [JsonProperty("reportDefinitionName")]
    public string? ReportDefinitionName { get; set; }

    [JsonProperty("subscriptionType")]
    public string? SubscriptionType { get; set; }

    [JsonProperty("reportName")]
    public string? ReportName { get; set; }

    [JsonProperty("reportMimeType")]
    public string? ReportMimeType { get; set; }

    [JsonProperty("reportFrequency")]
    public string? ReportFrequency { get; set; }

    [JsonProperty("reportInterval")]
    public string? ReportInterval { get; set; }

    [JsonProperty("timezone")]
    public string? Timezone { get; set; }

    [JsonProperty("startTime")]
    public string? StartTime { get; set; }

    [JsonProperty("startDay")]
    public long? StartDay { get; set; }

    [JsonProperty("subscriptionStatus")]
    public string? SubscriptionStatus { get; set; }
}
