using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Account
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("number")]
    public string? Number { get; set; }

    [JsonProperty("encoderId")]
    public string? EncoderId { get; set; }

    [JsonProperty("checkNumber")]
    public string? CheckNumber { get; set; }

    [JsonProperty("checkImageReferenceNumber")]
    public string? CheckImageReferenceNumber { get; set; }

    [JsonProperty("iban")]
    public string? Iban { get; set; }
}
