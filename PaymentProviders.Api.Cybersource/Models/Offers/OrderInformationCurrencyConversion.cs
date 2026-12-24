using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class OrderInformationCurrencyConversion
{
    [JsonProperty("type")]
    public string? Type { get; set; }
}
