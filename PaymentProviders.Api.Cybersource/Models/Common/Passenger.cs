using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Passenger
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("phone")]
    public string? Phone { get; set; }

    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    [JsonProperty("lastName")]
    public string? LastName { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("nationality")]
    public string? Nationality { get; set; }
}
