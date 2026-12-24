using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ErrorsDetails
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("location")]
    public string? Location { get; set; }
}
