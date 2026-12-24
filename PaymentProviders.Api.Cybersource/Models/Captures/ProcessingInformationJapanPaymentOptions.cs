using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ProcessingInformationJapanPaymentOptions
{
    [JsonProperty("paymentMethod")]
    public string? PaymentMethod { get; set; }

    [JsonProperty("bonuses")]
    public string? Bonuses { get; set; }

    [JsonProperty("installments")]
    public string? Installments { get; set; }

    [JsonProperty("firstBillingMonth")]
    public string? FirstBillingMonth { get; set; }

    [JsonProperty("bonusAmount")]
    public string? BonusAmount { get; set; }

    [JsonProperty("bonusMonth")]
    public string? BonusMonth { get; set; }

    [JsonProperty("secondBonusAmount")]
    public string? SecondBonusAmount { get; set; }

    [JsonProperty("secondBonusMonth")]
    public string? SecondBonusMonth { get; set; }
}
