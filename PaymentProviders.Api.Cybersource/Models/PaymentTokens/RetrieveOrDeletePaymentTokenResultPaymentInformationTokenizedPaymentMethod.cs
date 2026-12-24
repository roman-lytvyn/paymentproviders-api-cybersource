using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RetrieveOrDeletePaymentTokenResultPaymentInformationTokenizedPaymentMethod
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("usageType")]
    public string? UsageType { get; set; }
}
