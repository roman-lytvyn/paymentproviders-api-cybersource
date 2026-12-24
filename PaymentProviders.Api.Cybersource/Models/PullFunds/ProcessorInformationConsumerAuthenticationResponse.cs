using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ProcessorInformationConsumerAuthenticationResponse
{
    [JsonProperty("code")]
    public string? Code { get; set; }
}
