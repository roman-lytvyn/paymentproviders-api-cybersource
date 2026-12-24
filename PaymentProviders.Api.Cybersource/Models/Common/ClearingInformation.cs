using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ClearingInformation
{
    [JsonProperty("authorizationCharacteristicsIndicator")]
    public string? AuthorizationCharacteristicsIndicator { get; set; }

    [JsonProperty("accountfundingSource")]
    public string? AccountfundingSource { get; set; }

    [JsonProperty("cardholderIdMethod")]
    public string? CardholderIdMethod { get; set; }

    [JsonProperty("marketSpecificDataIdentifier")]
    public string? MarketSpecificDataIdentifier { get; set; }

    [JsonProperty("posEntryMode")]
    public string? PosEntryMode { get; set; }

    [JsonProperty("electronicCommerceIndicator")]
    public string? ElectronicCommerceIndicator { get; set; }

    [JsonProperty("spendQualifiedIndicator")]
    public string? SpendQualifiedIndicator { get; set; }

    [JsonProperty("validationCode")]
    public string? ValidationCode { get; set; }
}
