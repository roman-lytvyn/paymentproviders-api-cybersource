using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class IssuerInformation
{
    [JsonProperty("discretionaryData")]
    public string? DiscretionaryData { get; set; }
}
