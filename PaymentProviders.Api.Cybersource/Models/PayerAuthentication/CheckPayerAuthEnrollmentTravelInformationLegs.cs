using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CheckPayerAuthEnrollmentTravelInformationLegs
{
    [JsonProperty("origination")]
    public string? Origination { get; set; }

    [JsonProperty("destination")]
    public string? Destination { get; set; }

    [JsonProperty("carrierCode")]
    public string? CarrierCode { get; set; }

    [JsonProperty("departureDate")]
    public string? DepartureDate { get; set; }

    [JsonProperty("departureTime")]
    public long? DepartureTime { get; set; }
}
