using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Passcode
{
    [JsonProperty("value")]
    public string? Value { get; set; }
}
