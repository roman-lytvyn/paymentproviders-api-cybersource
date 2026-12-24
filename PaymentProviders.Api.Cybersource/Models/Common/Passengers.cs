using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Passengers
{
    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    [JsonProperty("lastName")]
    public string? LastName { get; set; }
}
