using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TestPayload
{
    [JsonProperty("message")]
    public string? Message { get; set; }
}
