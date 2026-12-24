using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefundPaymentResultLinks
{
    [JsonProperty("self")]
    public Self? Self { get; set; }

    [JsonProperty("void")]
    public Self? Void { get; set; }
}
