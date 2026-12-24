using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ProcessingInformationFundingOptions
{
    [JsonProperty("initiator")]
    public ProcessingInformationFundingOptionsInitiator? Initiator { get; set; }
}
