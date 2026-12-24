using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AncillaryInformation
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
    public List<Service>? Service { get; set; }

    [JsonProperty("feeDescription")]
    public string? FeeDescription { get; set; }
}
