using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PointOfServiceInformationEmv
{
    [JsonProperty("cardSequenceNumber")]
    public string? CardSequenceNumber { get; set; }
}
