using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PaymentTypeMethod
{
    [JsonProperty("name")]
    public string? Name { get; set; }
}
