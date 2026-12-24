using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateSubscriptionProcessingInformationAuthorizationOptions
{
    [JsonProperty("initiator")]
    public ProcessingInformationAuthorizationOptionsInitiator2? Initiator { get; set; }
}
