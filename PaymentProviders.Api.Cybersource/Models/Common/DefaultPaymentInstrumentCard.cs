using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class DefaultPaymentInstrumentCard
{
    [JsonProperty("expirationMonth")]
    public string? ExpirationMonth { get; set; }

    [JsonProperty("expirationYear")]
    public string? ExpirationYear { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("issueNumber")]
    public string? IssueNumber { get; set; }

    [JsonProperty("startMonth")]
    public string? StartMonth { get; set; }

    [JsonProperty("startYear")]
    public string? StartYear { get; set; }

    [JsonProperty("useAs")]
    public string? UseAs { get; set; }

    [JsonProperty("hash")]
    public string? Hash { get; set; }

    [JsonProperty("tokenizedInformation")]
    public TokenizedInformation? TokenizedInformation { get; set; }
}
