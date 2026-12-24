using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ProcessingInformationCaptureOptions
{
    [JsonProperty("finalCapture")]
    public string? FinalCapture { get; set; }
}
