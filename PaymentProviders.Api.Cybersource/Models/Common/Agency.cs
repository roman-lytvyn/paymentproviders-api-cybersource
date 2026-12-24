using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Agency
{
    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }
}
