using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCaseTravelInformation
{
    [JsonProperty("actualFinalDestination")]
    public string? ActualFinalDestination { get; set; }

    [JsonProperty("completeRoute")]
    public string? CompleteRoute { get; set; }

    [JsonProperty("departureTime")]
    public string? DepartureTime { get; set; }

    [JsonProperty("journeyType")]
    public string? JourneyType { get; set; }

    [JsonProperty("legs")]
    public List<CreateBundledDecisionManagerCaseTravelInformationLegs>? Legs { get; set; }

    [JsonProperty("numberOfPassengers")]
    public long? NumberOfPassengers { get; set; }

    [JsonProperty("passengers")]
    public List<Passengers>? Passengers { get; set; }

    [JsonProperty("lodging")]
    public TravelInformationLodging? Lodging { get; set; }
}
