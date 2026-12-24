using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ApCapture
{
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
