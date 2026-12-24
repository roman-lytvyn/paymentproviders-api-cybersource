using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Initiator
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("credentialStoredOnFile")]
    public bool? CredentialStoredOnFile { get; set; }

    [JsonProperty("storedCredentialUsed")]
    public bool? StoredCredentialUsed { get; set; }

    [JsonProperty("merchantInitiatedTransaction")]
    public MerchantInitiatedTransaction? MerchantInitiatedTransaction { get; set; }
}
