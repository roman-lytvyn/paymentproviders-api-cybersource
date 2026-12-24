using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class DirectDebit
{
    [JsonProperty("mandate")]
    public Mandate? Mandate { get; set; }
}
