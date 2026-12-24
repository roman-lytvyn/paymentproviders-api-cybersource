using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class InstrumentIdentifierProcessingInformation
{
    [JsonProperty("authorizationOptions")]
    public InstrumentIdentifierProcessingInformationAuthorizationOptions? AuthorizationOptions { get; set; }
}
