using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class VerifyCustomerAddressOrderInformationShipTo
{
    [JsonProperty("address1")]
    public string? Address1 { get; set; }

    [JsonProperty("address2")]
    public string? Address2 { get; set; }

    [JsonProperty("address3")]
    public string? Address3 { get; set; }

    [JsonProperty("address4")]
    public string? Address4 { get; set; }

    [JsonProperty("administrativeArea")]
    public string? AdministrativeArea { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("locality")]
    public string? Locality { get; set; }

    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }
}
