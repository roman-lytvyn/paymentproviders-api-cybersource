using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ApiConsumerAuthentication
{
    [JsonProperty("cavv")]
    public string? Cavv { get; set; }

    [JsonProperty("strongAuthentication")]
    public ConsumerAuthenticationStrongAuthentication? StrongAuthentication { get; set; }
}
