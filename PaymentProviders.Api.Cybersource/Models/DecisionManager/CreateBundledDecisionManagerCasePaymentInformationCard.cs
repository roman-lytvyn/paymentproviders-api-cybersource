using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCasePaymentInformationCard
{
    [JsonProperty("number")]
    public string? Number { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("bin")]
    public string? Bin { get; set; }

    [JsonProperty("expirationMonth")]
    public string? ExpirationMonth { get; set; }

    [JsonProperty("expirationYear")]
    public string? ExpirationYear { get; set; }
}
