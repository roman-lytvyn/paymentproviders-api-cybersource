using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class IncrementAuthProcessingInformationAuthorizationOptions
{
    [JsonProperty("initiator")]
    public AuthorizationOptionsInitiator? Initiator { get; set; }
}
