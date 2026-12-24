using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TravelInformationTransit
{
    [JsonProperty("airline")]
    public TransitAirline? Airline { get; set; }
}
