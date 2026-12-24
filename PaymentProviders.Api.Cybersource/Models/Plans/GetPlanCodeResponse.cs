using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetPlanCodeResponse
{
    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }
}
