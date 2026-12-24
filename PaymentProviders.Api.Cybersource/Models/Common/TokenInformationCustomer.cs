using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TokenInformationCustomer
{
    [JsonProperty("id")]
    public string? Id { get; set; }
}
