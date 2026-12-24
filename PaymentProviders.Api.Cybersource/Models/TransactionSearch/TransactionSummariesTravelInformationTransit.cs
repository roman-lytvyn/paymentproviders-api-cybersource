using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionSummariesTravelInformationTransit
{
    [JsonProperty("airline")]
    public TravelInformationTransitAirline2? Airline { get; set; }
}
