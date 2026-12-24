using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class FraudMarkingInformation
{
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
