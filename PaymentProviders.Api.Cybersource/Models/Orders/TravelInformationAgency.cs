using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TravelInformationAgency
{
    [JsonProperty("startDate")]
    public string? StartDate { get; set; }

    [JsonProperty("endDate")]
    public string? EndDate { get; set; }

    [JsonProperty("changeOfGuest")]
    public string? ChangeOfGuest { get; set; }

    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }

    [JsonProperty("locality")]
    public string? Locality { get; set; }

    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }
}
