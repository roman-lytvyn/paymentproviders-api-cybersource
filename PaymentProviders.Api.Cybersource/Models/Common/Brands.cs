using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Brands
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("brandName")]
    public string? BrandName { get; set; }
}
