using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class DigitalCurrency
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("rampProviderCountry")]
    public string? RampProviderCountry { get; set; }

    [JsonProperty("conversionAffiliate")]
    public string? ConversionAffiliate { get; set; }
}
