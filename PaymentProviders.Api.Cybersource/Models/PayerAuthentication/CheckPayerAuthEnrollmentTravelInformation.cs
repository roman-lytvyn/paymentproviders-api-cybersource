using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CheckPayerAuthEnrollmentTravelInformation
{
    [JsonProperty("legs")]
    public List<CheckPayerAuthEnrollmentTravelInformationLegs>? Legs { get; set; }

    [JsonProperty("numberOfPassengers")]
    public long? NumberOfPassengers { get; set; }

    [JsonProperty("passengers")]
    public List<Passengers>? Passengers { get; set; }
}
