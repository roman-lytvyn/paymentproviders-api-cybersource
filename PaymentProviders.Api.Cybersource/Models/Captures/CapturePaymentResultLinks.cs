using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CapturePaymentResultLinks
{
    [JsonProperty("self")]
    public Self? Self { get; set; }

    [JsonProperty("void")]
    public Self? Void { get; set; }

    [JsonProperty("refund")]
    public Self? Refund { get; set; }
}
