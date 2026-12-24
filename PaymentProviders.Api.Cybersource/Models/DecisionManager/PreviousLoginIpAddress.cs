using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PreviousLoginIpAddress
{
    [JsonProperty("postalCode")]
    public string? PostalCode { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }
}
