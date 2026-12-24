using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ServiceLocation
{
    [JsonProperty("locality")]
    public string? Locality { get; set; }

    [JsonProperty("countrySubdivisionCode")]
    public string? CountrySubdivisionCode { get; set; }

    [JsonProperty("countryCode")]
    public string? CountryCode { get; set; }

    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }
}
