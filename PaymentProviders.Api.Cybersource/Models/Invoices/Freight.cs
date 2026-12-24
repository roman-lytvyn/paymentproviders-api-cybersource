using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Freight
{
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    [JsonProperty("taxable")]
    public bool? Taxable { get; set; }

    [JsonProperty("taxRate")]
    public string? TaxRate { get; set; }
}
