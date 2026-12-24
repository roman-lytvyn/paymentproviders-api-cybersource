using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateFxRatesOrderInformationAmountDetails
{
    [JsonProperty("markupRate")]
    public string? MarkupRate { get; set; }

    [JsonProperty("settlementCurrency")]
    public string? SettlementCurrency { get; set; }

    [JsonProperty("originalAmount")]
    public string? OriginalAmount { get; set; }

    [JsonProperty("originalCurrency")]
    public string? OriginalCurrency { get; set; }

    [JsonProperty("destinationAmount")]
    public string? DestinationAmount { get; set; }

    [JsonProperty("destinationCurrency")]
    public string? DestinationCurrency { get; set; }
}
