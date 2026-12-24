using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class InstrumentIdentifierProcessingInformationAuthorizationOptions
{
    [JsonProperty("initiator")]
    public ProcessingInformationAuthorizationOptionsInitiator? Initiator { get; set; }
}
