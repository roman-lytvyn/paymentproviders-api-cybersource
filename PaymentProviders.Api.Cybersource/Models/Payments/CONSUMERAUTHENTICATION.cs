using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CONSUMERAUTHENTICATION
{
    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("reason")]
    public string? Reason { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }
}
