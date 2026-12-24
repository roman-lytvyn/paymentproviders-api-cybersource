using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class KeyInformation
{
    [JsonProperty("provider")]
    public string? Provider { get; set; }

    [JsonProperty("tenant")]
    public string? Tenant { get; set; }

    [JsonProperty("keyType")]
    public string? KeyType { get; set; }

    [JsonProperty("organizationId")]
    public string? OrganizationId { get; set; }

    [JsonProperty("clientKeyId")]
    public string? ClientKeyId { get; set; }

    [JsonProperty("keyId")]
    public string? KeyId { get; set; }

    [JsonProperty("key")]
    public string? Key { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("expiryDuration")]
    public string? ExpiryDuration { get; set; }
}
