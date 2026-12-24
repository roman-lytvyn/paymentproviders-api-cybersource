using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TravelInformationLodging
{
    [JsonProperty("checkInDate")]
    public string? CheckInDate { get; set; }

    [JsonProperty("checkOutDate")]
    public string? CheckOutDate { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }
}
