using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PointOfServiceInformation
{
    [JsonProperty("emv")]
    public PointOfServiceInformationEmv? Emv { get; set; }
}
