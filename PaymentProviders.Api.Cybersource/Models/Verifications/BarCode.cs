using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BarCode
{
    [JsonProperty("value")]
    public string? Value { get; set; }

    [JsonProperty("checkDigit")]
    public decimal? CheckDigit { get; set; }
}
