using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePaymentResultIssuerInformation
{
    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("discretionaryData")]
    public string? DiscretionaryData { get; set; }

    [JsonProperty("countrySpecificDiscretionaryData")]
    public string? CountrySpecificDiscretionaryData { get; set; }

    [JsonProperty("responseCode")]
    public string? ResponseCode { get; set; }

    [JsonProperty("pinRequestIndicator")]
    public string? PinRequestIndicator { get; set; }
}
