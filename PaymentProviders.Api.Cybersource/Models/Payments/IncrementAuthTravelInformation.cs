using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class IncrementAuthTravelInformation
{
    [JsonProperty("duration")]
    public string? Duration { get; set; }
}
