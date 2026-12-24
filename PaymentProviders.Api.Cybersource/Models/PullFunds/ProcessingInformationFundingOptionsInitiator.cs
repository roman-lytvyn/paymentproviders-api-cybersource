using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ProcessingInformationFundingOptionsInitiator
{
    [JsonProperty("originatorInitiatedTransaction")]
    public OriginatorInitiatedTransaction? OriginatorInitiatedTransaction { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("storedCredentialUsed")]
    public bool? StoredCredentialUsed { get; set; }

    [JsonProperty("credentialStoredOnFile")]
    public bool? CredentialStoredOnFile { get; set; }
}
