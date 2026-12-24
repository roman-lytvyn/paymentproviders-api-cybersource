using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultProcessingInformationCaptureOptions
{
    [JsonProperty("totalCaptureCount")]
    public long? TotalCaptureCount { get; set; }

    [JsonProperty("captureSequenceNumber")]
    public long? CaptureSequenceNumber { get; set; }
}
