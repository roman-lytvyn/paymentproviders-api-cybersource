using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class FundingOptions
{
    [JsonProperty("initiator")]
    public FundingOptionsInitiator? Initiator { get; set; }
}
