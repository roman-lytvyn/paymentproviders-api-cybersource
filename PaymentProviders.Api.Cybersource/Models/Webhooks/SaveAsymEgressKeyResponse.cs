using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SaveAsymEgressKeyResponse
{
    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }
}
