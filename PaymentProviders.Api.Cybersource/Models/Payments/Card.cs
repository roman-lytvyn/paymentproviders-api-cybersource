using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Card
{
    [JsonProperty("number")]
    public string? Number { get; set; }

    [JsonProperty("expirationMonth")]
    public string? ExpirationMonth { get; set; }

    [JsonProperty("expirationYear")]
    public string? ExpirationYear { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("useAs")]
    public string? UseAs { get; set; }

    [JsonProperty("sourceAccountType")]
    public string? SourceAccountType { get; set; }

    [JsonProperty("sourceAccountTypeDetails")]
    public string? SourceAccountTypeDetails { get; set; }

    [JsonProperty("securityCode")]
    public string? SecurityCode { get; set; }

    [JsonProperty("securityCodeIndicator")]
    public string? SecurityCodeIndicator { get; set; }

    [JsonProperty("accountEncoderId")]
    public string? AccountEncoderId { get; set; }

    [JsonProperty("issueNumber")]
    public string? IssueNumber { get; set; }

    [JsonProperty("startMonth")]
    public string? StartMonth { get; set; }

    [JsonProperty("startYear")]
    public string? StartYear { get; set; }

    [JsonProperty("productName")]
    public string? ProductName { get; set; }

    [JsonProperty("productSubtype")]
    public string? ProductSubtype { get; set; }

    [JsonProperty("typeSelectionIndicator")]
    public string? TypeSelectionIndicator { get; set; }
}
