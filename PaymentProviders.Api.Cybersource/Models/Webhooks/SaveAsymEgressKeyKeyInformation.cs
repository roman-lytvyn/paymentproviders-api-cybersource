using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SaveAsymEgressKeyKeyInformation
{
    [JsonProperty("provider")]
    public string? Provider { get; set; }

    [JsonProperty("tenant")]
    public string? Tenant { get; set; }

    [JsonProperty("keyType")]
    public string? KeyType { get; set; }

    [JsonProperty("organizationId")]
    public string? OrganizationId { get; set; }

    [JsonProperty("pub")]
    public string? Pub { get; set; }

    [JsonProperty("keyId")]
    public string? KeyId { get; set; }

    [JsonProperty("pvt")]
    public string? Pvt { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("expiryDuration")]
    public string? ExpiryDuration { get; set; }
}
