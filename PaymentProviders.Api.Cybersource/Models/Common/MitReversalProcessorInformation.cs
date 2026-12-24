using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class MitReversalProcessorInformation
{
    [JsonProperty("network")]
    public Network? Network { get; set; }
}
