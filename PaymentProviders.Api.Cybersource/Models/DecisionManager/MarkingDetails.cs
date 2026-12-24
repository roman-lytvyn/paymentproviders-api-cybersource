using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class MarkingDetails
{
    [JsonProperty("notes")]
    public string? Notes { get; set; }

    [JsonProperty("reason")]
    public string? Reason { get; set; }

    [JsonProperty("recordName")]
    public string? RecordName { get; set; }

    [JsonProperty("action")]
    public string? Action { get; set; }
}
