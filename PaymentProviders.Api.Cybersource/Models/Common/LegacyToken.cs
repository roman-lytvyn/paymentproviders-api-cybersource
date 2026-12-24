using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class LegacyToken
{
    [JsonProperty("id")]
    public string? Id { get; set; }
}
