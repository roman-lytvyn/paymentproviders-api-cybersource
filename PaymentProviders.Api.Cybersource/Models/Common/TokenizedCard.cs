using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TokenizedCard
{
    [JsonProperty("number")]
    public string? Number { get; set; }

    [JsonProperty("expirationMonth")]
    public string? ExpirationMonth { get; set; }

    [JsonProperty("expirationYear")]
    public string? ExpirationYear { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("cryptogram")]
    public string? Cryptogram { get; set; }

    [JsonProperty("requestorId")]
    public string? RequestorId { get; set; }

    [JsonProperty("transactionType")]
    public string? TransactionType { get; set; }

    [JsonProperty("assuranceLevel")]
    public string? AssuranceLevel { get; set; }

    [JsonProperty("storageMethod")]
    public string? StorageMethod { get; set; }

    [JsonProperty("securityCode")]
    public string? SecurityCode { get; set; }

    [JsonProperty("securityCodeIndicator")]
    public string? SecurityCodeIndicator { get; set; }

    [JsonProperty("assuranceMethod")]
    public string? AssuranceMethod { get; set; }
}
