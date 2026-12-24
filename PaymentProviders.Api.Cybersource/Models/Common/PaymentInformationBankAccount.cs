using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInformationBankAccount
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
}
