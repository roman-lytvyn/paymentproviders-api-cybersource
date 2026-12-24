using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RiskInformationBuyerHistoryCustomerAccount
{
    [JsonProperty("lastChangeDate")]
    public string? LastChangeDate { get; set; }

    [JsonProperty("creationHistory")]
    public string? CreationHistory { get; set; }

    [JsonProperty("modificationHistory")]
    public string? ModificationHistory { get; set; }

    [JsonProperty("passwordHistory")]
    public string? PasswordHistory { get; set; }

    [JsonProperty("createDate")]
    public string? CreateDate { get; set; }

    [JsonProperty("passwordChangeDate")]
    public string? PasswordChangeDate { get; set; }
}
