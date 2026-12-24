using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Config
{
    [JsonProperty("oAuthURL")]
    public string? OAuthURL { get; set; }

    [JsonProperty("oAuthTokenType")]
    public string? OAuthTokenType { get; set; }

    [JsonProperty("additionalConfig")]
    public AdditionalConfig? AdditionalConfig { get; set; }
}
