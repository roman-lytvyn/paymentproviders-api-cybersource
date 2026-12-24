using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ProcessingInformationRouting
{
    [JsonProperty("network")]
    public string? Network { get; set; }
}
