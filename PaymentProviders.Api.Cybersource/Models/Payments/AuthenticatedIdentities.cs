using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AuthenticatedIdentities
{
    [JsonProperty("data")]
    public string? Data { get; set; }

    [JsonProperty("provider")]
    public string? Provider { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("relyingPartyId")]
    public string? RelyingPartyId { get; set; }

    [JsonProperty("userAuthenticationMethod")]
    public string? UserAuthenticationMethod { get; set; }
}
