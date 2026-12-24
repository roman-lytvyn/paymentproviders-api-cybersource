using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class IssuedBy
{
    [JsonProperty("administrativeArea")]
    public string? AdministrativeArea { get; set; }
}
