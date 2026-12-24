using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInformationBankAccount5
{
    [JsonProperty("suffix")]
    public string? Suffix { get; set; }

    [JsonProperty("prefix")]
    public string? Prefix { get; set; }

    [JsonProperty("checkNumber")]
    public string? CheckNumber { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("checkDigit")]
    public string? CheckDigit { get; set; }

    [JsonProperty("encoderId")]
    public string? EncoderId { get; set; }
}
