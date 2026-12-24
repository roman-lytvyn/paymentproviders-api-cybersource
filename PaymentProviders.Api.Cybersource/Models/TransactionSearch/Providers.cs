using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Providers
{
    [JsonProperty("fingerprint")]
    public Fingerprint? Fingerprint { get; set; }
}
