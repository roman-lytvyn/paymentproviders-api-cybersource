using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OctCreatePaymentResultIssuerInformation
{
    [JsonProperty("octDomesticParticipantIndicator")]
    public bool? OctDomesticParticipantIndicator { get; set; }

    [JsonProperty("octCrossBorderParticipantIndicator")]
    public bool? OctCrossBorderParticipantIndicator { get; set; }

    [JsonProperty("octMoneyTransferDomesticIndicator")]
    public bool? OctMoneyTransferDomesticIndicator { get; set; }

    [JsonProperty("octMoneyTransferCrossBorderIndicator")]
    public bool? OctMoneyTransferCrossBorderIndicator { get; set; }

    [JsonProperty("octMoneyTransferFastFundsDomesticIndicator")]
    public bool? OctMoneyTransferFastFundsDomesticIndicator { get; set; }

    [JsonProperty("octMoneyTransferFastFundsCrossBorderIndicator")]
    public bool? OctMoneyTransferFastFundsCrossBorderIndicator { get; set; }

    [JsonProperty("octMoneyTransferMerchantCountryRestricted")]
    public bool? OctMoneyTransferMerchantCountryRestricted { get; set; }

    [JsonProperty("octNonMoneyTransferDomesticIndicator")]
    public bool? OctNonMoneyTransferDomesticIndicator { get; set; }

    [JsonProperty("octNonMoneyTransferCrossBorderIndicator")]
    public bool? OctNonMoneyTransferCrossBorderIndicator { get; set; }

    [JsonProperty("octNonMoneyTransferFastFundsDomesticIndicator")]
    public bool? OctNonMoneyTransferFastFundsDomesticIndicator { get; set; }

    [JsonProperty("octNonMoneyTransferFastFundsCrossBorderIndicator")]
    public bool? OctNonMoneyTransferFastFundsCrossBorderIndicator { get; set; }

    [JsonProperty("octOnlineGamblingDomesticIndicator")]
    public bool? OctOnlineGamblingDomesticIndicator { get; set; }

    [JsonProperty("octOnlineGamblingCrossBorderIndicator")]
    public bool? OctOnlineGamblingCrossBorderIndicator { get; set; }

    [JsonProperty("octOnlineGamblingFastFundsDomesticIndicator")]
    public bool? OctOnlineGamblingFastFundsDomesticIndicator { get; set; }

    [JsonProperty("octOnlineGamblingFastFundsCrossBorderIndicator")]
    public bool? OctOnlineGamblingFastFundsCrossBorderIndicator { get; set; }

    [JsonProperty("serviceProcessingType")]
    public string? ServiceProcessingType { get; set; }
}
