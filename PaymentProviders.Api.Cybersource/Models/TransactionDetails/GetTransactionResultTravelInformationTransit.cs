using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultTravelInformationTransit
{
    [JsonProperty("airline")]
    public TravelInformationTransitAirline? Airline { get; set; }
}
