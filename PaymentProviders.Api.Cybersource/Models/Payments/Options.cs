using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Options
{
    [JsonProperty("id")]
    public string? Id { get; set; }
}
