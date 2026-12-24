using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CommentDecisionManagerCaseRequest
{
    [JsonProperty("comments")]
    public string? Comments { get; set; }
}
