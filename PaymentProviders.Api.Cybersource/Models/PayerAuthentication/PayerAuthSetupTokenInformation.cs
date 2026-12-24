using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PayerAuthSetupTokenInformation
{
    [JsonProperty("transientToken")]
    public string? TransientToken { get; set; }

    [JsonProperty("jti")]
    public string? Jti { get; set; }
}
