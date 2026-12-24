using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class DeletePlanResponse
{
    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }
}
