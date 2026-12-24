using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Travel
{
    [JsonProperty("actualFinalDestination")]
    public ActualFinalDestination? ActualFinalDestination { get; set; }

    [JsonProperty("firstDeparture")]
    public FirstDeparture? FirstDeparture { get; set; }

    [JsonProperty("firstDestination")]
    public FirstDestination? FirstDestination { get; set; }

    [JsonProperty("lastDestination")]
    public LastDestination? LastDestination { get; set; }
}
