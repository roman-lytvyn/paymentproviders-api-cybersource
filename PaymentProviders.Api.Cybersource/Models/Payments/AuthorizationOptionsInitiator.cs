using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AuthorizationOptionsInitiator
{
    [JsonProperty("storedCredentialUsed")]
    public bool? StoredCredentialUsed { get; set; }
}
