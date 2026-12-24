using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateCreditTokenInformation
{
    [JsonProperty("jti")]
    public string? Jti { get; set; }

    [JsonProperty("transientTokenJwt")]
    public string? TransientTokenJwt { get; set; }

    [JsonProperty("networkTokenOption")]
    public string? NetworkTokenOption { get; set; }

    [JsonProperty("tokenProvisioningInformation")]
    public TokenProvisioningInformation? TokenProvisioningInformation { get; set; }
}
