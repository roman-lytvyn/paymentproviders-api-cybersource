using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInformationTokenizedCard
{
    [JsonProperty("cryptogram")]
    public string? Cryptogram { get; set; }

    [JsonProperty("expirationMonth")]
    public string? ExpirationMonth { get; set; }

    [JsonProperty("expirationYear")]
    public string? ExpirationYear { get; set; }

    [JsonProperty("number")]
    public string? Number { get; set; }

    [JsonProperty("transactionType")]
    public string? TransactionType { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }
}
