using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AirlineAncillaryInformation
{
    [JsonProperty("ticketNumber")]
    public string? TicketNumber { get; set; }

    [JsonProperty("passengerName")]
    public string? PassengerName { get; set; }

    [JsonProperty("connectedTicketNumber")]
    public string? ConnectedTicketNumber { get; set; }

    [JsonProperty("creditReasonIndicator")]
    public string? CreditReasonIndicator { get; set; }

    [JsonProperty("service")]
    public List<AncillaryInformationService>? Service { get; set; }
}
