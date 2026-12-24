using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Buyer
{
    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("firstName")]
    public string? FirstName { get; set; }

    [JsonProperty("lastName")]
    public string? LastName { get; set; }

    [JsonProperty("phoneNumber")]
    public string? PhoneNumber { get; set; }
}
