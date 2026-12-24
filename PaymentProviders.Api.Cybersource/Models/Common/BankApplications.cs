using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BankApplications
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("address")]
    public string? Address { get; set; }
}
