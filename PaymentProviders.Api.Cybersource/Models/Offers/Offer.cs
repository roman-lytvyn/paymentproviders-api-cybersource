using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Offer
{
    [JsonProperty("originalAmount")]
    public string? OriginalAmount { get; set; }

    [JsonProperty("originalCurrency")]
    public string? OriginalCurrency { get; set; }

    [JsonProperty("amount")]
    public string? Amount { get; set; }

    [JsonProperty("currency")]
    public string? Currency { get; set; }

    [JsonProperty("exchangeRate")]
    public string? ExchangeRate { get; set; }

    [JsonProperty("exchangeRateInverted")]
    public bool? ExchangeRateInverted { get; set; }

    [JsonProperty("marginRate")]
    public string? MarginRate { get; set; }

    [JsonProperty("rateSource")]
    public string? RateSource { get; set; }

    [JsonProperty("exchangeRateTimeUtc")]
    public string? ExchangeRateTimeUtc { get; set; }

    [JsonProperty("exchangeRateExpirationTimeUtc")]
    public string? ExchangeRateExpirationTimeUtc { get; set; }

    [JsonProperty("rateId")]
    public string? RateId { get; set; }
}
