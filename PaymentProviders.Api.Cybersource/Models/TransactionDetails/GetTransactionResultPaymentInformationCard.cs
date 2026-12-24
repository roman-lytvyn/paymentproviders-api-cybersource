using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultPaymentInformationCard
{
    [JsonProperty("suffix")]
    public string? Suffix { get; set; }

    [JsonProperty("prefix")]
    public string? Prefix { get; set; }

    [JsonProperty("expirationMonth")]
    public string? ExpirationMonth { get; set; }

    [JsonProperty("expirationYear")]
    public string? ExpirationYear { get; set; }

    [JsonProperty("startMonth")]
    public string? StartMonth { get; set; }

    [JsonProperty("startYear")]
    public string? StartYear { get; set; }

    [JsonProperty("issueNumber")]
    public string? IssueNumber { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("brandName")]
    public string? BrandName { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("accountEncoderId")]
    public string? AccountEncoderId { get; set; }

    [JsonProperty("useAs")]
    public string? UseAs { get; set; }
}
