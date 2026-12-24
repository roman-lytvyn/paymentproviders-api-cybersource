using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CapturePaymentResultEmbeddedActions
{
    [JsonProperty("ap_capture")]
    public ApCapture? ApCapture { get; set; }
}
