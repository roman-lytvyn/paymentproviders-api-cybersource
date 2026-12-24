using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Reason
{
    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("description")]
    public string? Description { get; set; }
}
