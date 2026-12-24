using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ProgramIndicators
{
    [JsonProperty("quickPayment")]
    public bool? QuickPayment { get; set; }

    [JsonProperty("qrInitiated")]
    public bool? QrInitiated { get; set; }
}
