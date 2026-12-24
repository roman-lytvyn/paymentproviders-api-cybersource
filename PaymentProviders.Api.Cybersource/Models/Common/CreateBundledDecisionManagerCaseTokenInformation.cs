using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCaseTokenInformation
{
    [JsonProperty("jti")]
    public string? Jti { get; set; }
}
