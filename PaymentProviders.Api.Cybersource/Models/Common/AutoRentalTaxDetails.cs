using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AutoRentalTaxDetails
{
    [JsonProperty("amount")]
    public string? Amount { get; set; }

    [JsonProperty("rate")]
    public string? Rate { get; set; }

    [JsonProperty("applied")]
    public bool? Applied { get; set; }

    [JsonProperty("exemptionCode")]
    public string? ExemptionCode { get; set; }

    [JsonProperty("taxType")]
    public string? TaxType { get; set; }

    [JsonProperty("taxSummary")]
    public string? TaxSummary { get; set; }
}
