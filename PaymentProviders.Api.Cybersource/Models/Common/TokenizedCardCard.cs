using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TokenizedCardCard
{
    [JsonProperty("number")]
    public string? Number { get; set; }

    [JsonProperty("expirationMonth")]
    public string? ExpirationMonth { get; set; }

    [JsonProperty("expirationYear")]
    public string? ExpirationYear { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("suffix")]
    public string? Suffix { get; set; }

    [JsonProperty("issueDate")]
    public string? IssueDate { get; set; }

    [JsonProperty("activationDate")]
    public string? ActivationDate { get; set; }

    [JsonProperty("expirationPrinted")]
    public bool? ExpirationPrinted { get; set; }

    [JsonProperty("securityCodePrinted")]
    public bool? SecurityCodePrinted { get; set; }

    [JsonProperty("termsAndConditions")]
    public TermsAndConditions? TermsAndConditions { get; set; }
}
