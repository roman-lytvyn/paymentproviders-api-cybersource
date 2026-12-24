using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Customer
{
    [JsonProperty("customerId")]
    public string? CustomerId { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }
}
