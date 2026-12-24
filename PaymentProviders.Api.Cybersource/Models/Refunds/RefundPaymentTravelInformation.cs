using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefundPaymentTravelInformation
{
    [JsonProperty("duration")]
    public string? Duration { get; set; }

    [JsonProperty("agency")]
    public Agency? Agency { get; set; }

    [JsonProperty("autoRental")]
    public AutoRental? AutoRental { get; set; }

    [JsonProperty("lodging")]
    public Lodging? Lodging { get; set; }

    [JsonProperty("transit")]
    public TravelInformationTransit? Transit { get; set; }

    [JsonProperty("vehicleData")]
    public VehicleData? VehicleData { get; set; }
}
