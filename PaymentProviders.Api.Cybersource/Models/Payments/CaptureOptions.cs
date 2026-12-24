using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CaptureOptions
{
    [JsonProperty("captureSequenceNumber")]
    public long? CaptureSequenceNumber { get; set; }

    [JsonProperty("totalCaptureCount")]
    public long? TotalCaptureCount { get; set; }

    [JsonProperty("dateToCapture")]
    public string? DateToCapture { get; set; }

    [JsonProperty("isFinal")]
    public string? IsFinal { get; set; }

    [JsonProperty("notes")]
    public string? Notes { get; set; }

    [JsonProperty("reconciliationId")]
    public string? ReconciliationId { get; set; }

    [JsonProperty("reconciliationIdAlternate")]
    public string? ReconciliationIdAlternate { get; set; }
}
