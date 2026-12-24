using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TravelInformationTransitAirline
{
    [JsonProperty("passengerName")]
    public string? PassengerName { get; set; }

    [JsonProperty("ticketNumber")]
    public string? TicketNumber { get; set; }
}
