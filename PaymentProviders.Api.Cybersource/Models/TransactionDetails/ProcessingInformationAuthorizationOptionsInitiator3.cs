using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ProcessingInformationAuthorizationOptionsInitiator3
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("credentialStoredOnFile")]
    public string? CredentialStoredOnFile { get; set; }

    [JsonProperty("storedCredentialUsed")]
    public string? StoredCredentialUsed { get; set; }

    [JsonProperty("merchantInitiatedTransaction")]
    public AuthorizationOptionsInitiatorMerchantInitiatedTransaction? MerchantInitiatedTransaction { get; set; }
}
