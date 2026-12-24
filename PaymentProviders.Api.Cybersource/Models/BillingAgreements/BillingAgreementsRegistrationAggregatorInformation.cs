using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsRegistrationAggregatorInformation
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("subMerchant")]
    public SubMerchant? SubMerchant { get; set; }
}
