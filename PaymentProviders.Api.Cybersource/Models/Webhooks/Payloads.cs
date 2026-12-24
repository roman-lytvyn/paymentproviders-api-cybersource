using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Payloads
{
    [JsonProperty("testPayload")]
    public TestPayload? TestPayload { get; set; }
}
