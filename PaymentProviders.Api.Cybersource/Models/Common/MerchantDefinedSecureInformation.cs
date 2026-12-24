using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class MerchantDefinedSecureInformation
{
    [JsonProperty("secure1")]
    public string? Secure1 { get; set; }

    [JsonProperty("secure2")]
    public string? Secure2 { get; set; }

    [JsonProperty("secure3")]
    public string? Secure3 { get; set; }

    [JsonProperty("secure4")]
    public string? Secure4 { get; set; }
}
