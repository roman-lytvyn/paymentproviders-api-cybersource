using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ReportDefinitions
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("reportDefinitionId")]
    public long? ReportDefinitionId { get; set; }

    [JsonProperty("reportDefintionName")]
    public string? ReportDefintionName { get; set; }

    [JsonProperty("supportedFormats")]
    public List<string>? SupportedFormats { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("defaultSettings")]
    public DefaultSettings? DefaultSettings { get; set; }

    [JsonProperty("subscriptionType")]
    public string? SubscriptionType { get; set; }
}
