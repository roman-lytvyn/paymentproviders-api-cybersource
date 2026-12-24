using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CustomRedirectUrls
{
    [JsonProperty("paymentAccepted")]
    public string? PaymentAccepted { get; set; }

    [JsonProperty("paymentRejected")]
    public string? PaymentRejected { get; set; }

    [JsonProperty("paymentPending")]
    public string? PaymentPending { get; set; }
}
