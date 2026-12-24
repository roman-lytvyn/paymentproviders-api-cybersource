using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Ivr
{
    [JsonProperty("enabledMessage")]
    public bool? EnabledMessage { get; set; }

    [JsonProperty("encryptionKey")]
    public string? EncryptionKey { get; set; }

    [JsonProperty("encryptionMandatory")]
    public bool? EncryptionMandatory { get; set; }

    [JsonProperty("encryptionType")]
    public string? EncryptionType { get; set; }

    [JsonProperty("label")]
    public string? Label { get; set; }

    [JsonProperty("prompt")]
    public string? Prompt { get; set; }

    [JsonProperty("statusMessage")]
    public string? StatusMessage { get; set; }
}
