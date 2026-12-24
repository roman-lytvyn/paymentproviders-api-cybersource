using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TravelInformationLegs
{
    [JsonProperty("flightNumber")]
    public string? FlightNumber { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }
}
