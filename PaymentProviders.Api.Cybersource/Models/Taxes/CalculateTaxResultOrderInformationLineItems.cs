using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CalculateTaxResultOrderInformationLineItems
{
    [JsonProperty("taxDetails")]
    public List<LineItemsTaxDetails>? TaxDetails { get; set; }

    [JsonProperty("jurisdiction")]
    public List<Jurisdiction>? Jurisdiction { get; set; }

    [JsonProperty("exemptAmount")]
    public string? ExemptAmount { get; set; }

    [JsonProperty("taxableAmount")]
    public string? TaxableAmount { get; set; }

    [JsonProperty("taxAmount")]
    public string? TaxAmount { get; set; }
}
