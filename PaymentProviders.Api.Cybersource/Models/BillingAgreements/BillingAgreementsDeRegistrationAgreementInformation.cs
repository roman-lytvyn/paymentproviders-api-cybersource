using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsDeRegistrationAgreementInformation
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("eSignIndicator")]
    public string? ESignIndicator { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("frequency")]
    public string? Frequency { get; set; }

    [JsonProperty("dateRevoked")]
    public string? DateRevoked { get; set; }
}
