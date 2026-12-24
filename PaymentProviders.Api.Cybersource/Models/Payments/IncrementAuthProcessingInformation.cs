using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class IncrementAuthProcessingInformation
{
    [JsonProperty("authorizationOptions")]
    public IncrementAuthProcessingInformationAuthorizationOptions? AuthorizationOptions { get; set; }

    [JsonProperty("network")]
    public Network? Network { get; set; }
}
