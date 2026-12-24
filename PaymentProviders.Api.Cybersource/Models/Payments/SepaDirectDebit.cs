using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SepaDirectDebit
{
    [JsonProperty("reference")]
    public string? Reference { get; set; }

    [JsonProperty("signatureDate")]
    public string? SignatureDate { get; set; }

    [JsonProperty("url")]
    public string? Url { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }
}
