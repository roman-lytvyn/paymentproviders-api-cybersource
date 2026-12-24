using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetSubscriptionCodeResponse
{
    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }
}
