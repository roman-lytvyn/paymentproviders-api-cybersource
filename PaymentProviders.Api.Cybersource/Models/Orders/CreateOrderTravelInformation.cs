using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateOrderTravelInformation
{
    [JsonProperty("agency")]
    public TravelInformationAgency? Agency { get; set; }

    [JsonProperty("journeyType")]
    public string? JourneyType { get; set; }

    [JsonProperty("actualFinalDestination")]
    public string? ActualFinalDestination { get; set; }
}
