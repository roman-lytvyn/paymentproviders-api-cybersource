using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCaseConsumerAuthenticationInformationStrongAuthentication
{
    [JsonProperty("authenticationIndicator")]
    public string? AuthenticationIndicator { get; set; }
}
