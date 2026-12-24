using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInformationBrands
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("brandName")]
    public string? BrandName { get; set; }
}
