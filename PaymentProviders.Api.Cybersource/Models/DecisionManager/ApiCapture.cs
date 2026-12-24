using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ApiCapture
{
    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("_links")]
    public CaptureLinks? Links { get; set; }
}
