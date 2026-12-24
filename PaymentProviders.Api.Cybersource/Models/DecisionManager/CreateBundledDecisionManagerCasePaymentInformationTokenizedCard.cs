using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCasePaymentInformationTokenizedCard
{
    [JsonProperty("transactionType")]
    public string? TransactionType { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("number")]
    public string? Number { get; set; }

    [JsonProperty("expirationMonth")]
    public string? ExpirationMonth { get; set; }

    [JsonProperty("expirationYear")]
    public string? ExpirationYear { get; set; }
}
