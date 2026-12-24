using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Address1
{
    [JsonProperty("withApartment")]
    public string? WithApartment { get; set; }

    [JsonProperty("withoutApartment")]
    public string? WithoutApartment { get; set; }
}
