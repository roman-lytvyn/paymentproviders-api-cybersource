using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInformationFeatures
{
    [JsonProperty("accountFundingSource")]
    public string? AccountFundingSource { get; set; }

    [JsonProperty("accountFundingSourceSubType")]
    public string? AccountFundingSourceSubType { get; set; }

    [JsonProperty("cardProduct")]
    public string? CardProduct { get; set; }

    [JsonProperty("messageType")]
    public string? MessageType { get; set; }

    [JsonProperty("acceptanceLevel")]
    public string? AcceptanceLevel { get; set; }

    [JsonProperty("cardPlatform")]
    public string? CardPlatform { get; set; }

    [JsonProperty("comboCard")]
    public string? ComboCard { get; set; }
}
