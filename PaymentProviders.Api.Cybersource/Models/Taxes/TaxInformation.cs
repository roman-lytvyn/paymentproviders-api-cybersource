using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TaxInformation
{
    [JsonProperty("reportingDate")]
    public string? ReportingDate { get; set; }

    [JsonProperty("dateOverrideReason")]
    public string? DateOverrideReason { get; set; }

    [JsonProperty("nexus")]
    public List<string>? Nexus { get; set; }

    [JsonProperty("noNexus")]
    public List<string>? NoNexus { get; set; }

    [JsonProperty("showTaxPerLineItem")]
    public string? ShowTaxPerLineItem { get; set; }

    [JsonProperty("commitIndicator")]
    public bool? CommitIndicator { get; set; }

    [JsonProperty("refundIndicator")]
    public bool? RefundIndicator { get; set; }
}
