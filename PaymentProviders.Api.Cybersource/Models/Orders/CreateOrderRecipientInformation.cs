using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderRecipientInformation
{
    [JsonProperty("accountId")]
    public string? AccountId { get; set; }

    [JsonProperty("createDate")]
    public string? CreateDate { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }

    [JsonProperty("businessName")]
    public string? BusinessName { get; set; }

    [JsonProperty("riskPopularityScore")]
    public string? RiskPopularityScore { get; set; }
}
