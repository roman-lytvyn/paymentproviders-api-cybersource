using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PushFunds
{
    [JsonProperty("moneyTransferFastFundsCrossBorder")]
    public string? MoneyTransferFastFundsCrossBorder { get; set; }

    [JsonProperty("moneyTransferFastFundsDomestic")]
    public string? MoneyTransferFastFundsDomestic { get; set; }

    [JsonProperty("moneyTransferCrossBorder")]
    public string? MoneyTransferCrossBorder { get; set; }

    [JsonProperty("moneyTransferDomestic")]
    public string? MoneyTransferDomestic { get; set; }

    [JsonProperty("nonMoneyTransferFastFundsCrossBorder")]
    public string? NonMoneyTransferFastFundsCrossBorder { get; set; }

    [JsonProperty("nonMoneyTransferFastFundsDomestic")]
    public string? NonMoneyTransferFastFundsDomestic { get; set; }

    [JsonProperty("nonMoneyTransferCrossBorder")]
    public string? NonMoneyTransferCrossBorder { get; set; }

    [JsonProperty("nonMoneyTransferDomestic")]
    public string? NonMoneyTransferDomestic { get; set; }

    [JsonProperty("onlineGamblingFastFundsCrossBorder")]
    public string? OnlineGamblingFastFundsCrossBorder { get; set; }

    [JsonProperty("onlineGamblingFastFundsDomestic")]
    public string? OnlineGamblingFastFundsDomestic { get; set; }

    [JsonProperty("onlineGamblingCrossBorder")]
    public string? OnlineGamblingCrossBorder { get; set; }

    [JsonProperty("onlineGamblingDomestic")]
    public string? OnlineGamblingDomestic { get; set; }

    [JsonProperty("domesticParticipant")]
    public string? DomesticParticipant { get; set; }

    [JsonProperty("crossBorderParticipant")]
    public string? CrossBorderParticipant { get; set; }
}
