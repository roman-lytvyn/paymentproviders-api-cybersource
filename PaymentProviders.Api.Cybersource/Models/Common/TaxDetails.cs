using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TaxDetails
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("amount")]
    public string? Amount { get; set; }

    [JsonProperty("rate")]
    public string? Rate { get; set; }

    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("taxId")]
    public string? TaxId { get; set; }

    [JsonProperty("applied")]
    public bool? Applied { get; set; }

    [JsonProperty("exemptionCode")]
    public string? ExemptionCode { get; set; }
}
