using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CurrencyConversion
{
    [JsonProperty("indicator")]
    public string? Indicator { get; set; }

    [JsonProperty("reconciliationId")]
    public string? ReconciliationId { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }
}
