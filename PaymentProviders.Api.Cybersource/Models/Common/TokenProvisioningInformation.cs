using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TokenProvisioningInformation
{
    [JsonProperty("consumerConsentObtained")]
    public bool? ConsumerConsentObtained { get; set; }

    [JsonProperty("multiFactorAuthenticated")]
    public bool? MultiFactorAuthenticated { get; set; }
}
