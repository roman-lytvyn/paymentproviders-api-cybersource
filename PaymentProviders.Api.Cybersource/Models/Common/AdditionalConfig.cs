using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AdditionalConfig
{
    [JsonProperty("aud")]
    public string? Aud { get; set; }

    [JsonProperty("client_id")]
    public string? ClientId { get; set; }

    [JsonProperty("keyId")]
    public string? KeyId { get; set; }

    [JsonProperty("scope")]
    public string? Scope { get; set; }
}
