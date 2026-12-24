using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentInsightsInformation
{
    [JsonProperty("responseInsights")]
    public ResponseInsights? ResponseInsights { get; set; }

    [JsonProperty("orchestration")]
    public Orchestration? Orchestration { get; set; }
}
