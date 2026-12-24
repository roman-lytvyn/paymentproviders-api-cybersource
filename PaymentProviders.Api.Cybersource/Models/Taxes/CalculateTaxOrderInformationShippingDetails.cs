using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CalculateTaxOrderInformationShippingDetails
{
    [JsonProperty("shipFromLocality")]
    public string? ShipFromLocality { get; set; }

    [JsonProperty("shipFromCountry")]
    public string? ShipFromCountry { get; set; }

    [JsonProperty("shipFromPostalCode")]
    public string? ShipFromPostalCode { get; set; }

    [JsonProperty("shipFromAdministrativeArea")]
    public string? ShipFromAdministrativeArea { get; set; }
}
