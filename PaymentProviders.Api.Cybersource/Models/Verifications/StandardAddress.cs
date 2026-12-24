using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class StandardAddress
{
    [JsonProperty("address1")]
    public Address1? Address1 { get; set; }

    [JsonProperty("address2")]
    public string? Address2 { get; set; }

    [JsonProperty("address3")]
    public string? Address3 { get; set; }

    [JsonProperty("address4")]
    public string? Address4 { get; set; }

    [JsonProperty("locality")]
    public string? Locality { get; set; }

    [JsonProperty("county")]
    public string? County { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("csz")]
    public string? Csz { get; set; }

    [JsonProperty("isoCountry")]
    public string? IsoCountry { get; set; }

    [JsonProperty("administrativeArea")]
    public string? AdministrativeArea { get; set; }

    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }
}
