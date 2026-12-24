using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ProcessorInformationRouting
{
    [JsonProperty("network")]
    public string? Network { get; set; }
}
