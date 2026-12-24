using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Jurisdiction
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("taxName")]
    public string? TaxName { get; set; }

    [JsonProperty("taxAmount")]
    public string? TaxAmount { get; set; }

    [JsonProperty("taxable")]
    public string? Taxable { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("rate")]
    public string? Rate { get; set; }

    [JsonProperty("region")]
    public string? Region { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }
}
