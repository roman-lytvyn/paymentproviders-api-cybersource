using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateFxRatesResultOrderInformationAmountDetails
{
    [JsonProperty("markupRate")]
    public string? MarkupRate { get; set; }

    [JsonProperty("exchangeRate")]
    public string? ExchangeRate { get; set; }

    [JsonProperty("originalAmount")]
    public string? OriginalAmount { get; set; }

    [JsonProperty("destinationAmount")]
    public string? DestinationAmount { get; set; }

    [JsonProperty("originalAmountWithoutMarkup")]
    public string? OriginalAmountWithoutMarkup { get; set; }

    [JsonProperty("settlementAmount")]
    public string? SettlementAmount { get; set; }

    [JsonProperty("settlementCurrency")]
    public string? SettlementCurrency { get; set; }

    [JsonProperty("settlementExchangeRate")]
    public string? SettlementExchangeRate { get; set; }
}
