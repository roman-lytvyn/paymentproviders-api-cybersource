using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ActualFinalDestination
{
    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("locality")]
    public string? Locality { get; set; }

    [JsonProperty("latitude")]
    public string? Latitude { get; set; }

    [JsonProperty("longitude")]
    public string? Longitude { get; set; }
}
