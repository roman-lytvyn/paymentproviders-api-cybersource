using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CommentDecisionManagerCaseResponse
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }
}
