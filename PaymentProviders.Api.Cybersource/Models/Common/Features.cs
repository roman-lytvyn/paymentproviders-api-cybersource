using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Features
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

    [JsonProperty("corporatePurchase")]
    public bool? CorporatePurchase { get; set; }

    [JsonProperty("healthCard")]
    public bool? HealthCard { get; set; }

    [JsonProperty("sharedBIN")]
    public bool? SharedBIN { get; set; }

    [JsonProperty("posDomesticOnly")]
    public bool? PosDomesticOnly { get; set; }

    [JsonProperty("gamblingAllowed")]
    public bool? GamblingAllowed { get; set; }

    [JsonProperty("commercialCardLevel2")]
    public bool? CommercialCardLevel2 { get; set; }

    [JsonProperty("commercialCardLevel3")]
    public bool? CommercialCardLevel3 { get; set; }

    [JsonProperty("exemptBIN")]
    public bool? ExemptBIN { get; set; }

    [JsonProperty("accountLevelManagement")]
    public bool? AccountLevelManagement { get; set; }

    [JsonProperty("onlineGamblingBlock")]
    public bool? OnlineGamblingBlock { get; set; }

    [JsonProperty("autoSubstantiation")]
    public bool? AutoSubstantiation { get; set; }

    [JsonProperty("flexCredential")]
    public bool? FlexCredential { get; set; }

    [JsonProperty("productId")]
    public string? ProductId { get; set; }

    [JsonProperty("productIdSubtype")]
    public string? ProductIdSubtype { get; set; }

    [JsonProperty("threeDSSupport")]
    public bool? ThreeDSSupport { get; set; }

    [JsonProperty("siEligible")]
    public bool? SiEligible { get; set; }

    [JsonProperty("emiEligible")]
    public bool? EmiEligible { get; set; }

    [JsonProperty("fleetCard")]
    public bool? FleetCard { get; set; }

    [JsonProperty("atmEnabled")]
    public bool? AtmEnabled { get; set; }

    [JsonProperty("posEnabled")]
    public bool? PosEnabled { get; set; }

    [JsonProperty("ecomEnabled")]
    public bool? EcomEnabled { get; set; }
}
