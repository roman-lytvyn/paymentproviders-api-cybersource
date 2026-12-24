using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ProcessingInformationRefundOptions
{
    [JsonProperty("reason")]
    public string? Reason { get; set; }

    [JsonProperty("reconciliationIdAlternate")]
    public string? ReconciliationIdAlternate { get; set; }

    [JsonProperty("skipFastRefund")]
    public bool? SkipFastRefund { get; set; }
}
