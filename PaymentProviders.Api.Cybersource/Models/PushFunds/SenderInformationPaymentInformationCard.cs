using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SenderInformationPaymentInformationCard
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("securityCode")]
    public string? SecurityCode { get; set; }

    [JsonProperty("sourceAccountType")]
    public string? SourceAccountType { get; set; }

    [JsonProperty("number")]
    public string? Number { get; set; }

    [JsonProperty("expirationMonth")]
    public string? ExpirationMonth { get; set; }

    [JsonProperty("expirationYear")]
    public string? ExpirationYear { get; set; }
}
