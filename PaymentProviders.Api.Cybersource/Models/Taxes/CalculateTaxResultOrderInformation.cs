using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CalculateTaxResultOrderInformation
{
    [JsonProperty("exemptAmount")]
    public string? ExemptAmount { get; set; }

    [JsonProperty("taxableAmount")]
    public string? TaxableAmount { get; set; }

    [JsonProperty("taxAmount")]
    public string? TaxAmount { get; set; }

    [JsonProperty("lineItems")]
    public List<CalculateTaxResultOrderInformationLineItems>? LineItems { get; set; }

    [JsonProperty("taxDetails")]
    public List<LineItemsTaxDetails>? TaxDetails { get; set; }

    [JsonProperty("amountDetails")]
    public ReversalInformationAmountDetails? AmountDetails { get; set; }
}
