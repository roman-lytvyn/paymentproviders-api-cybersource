using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AccountAlias
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("type")]
    public string? Type { get; set; }
}
