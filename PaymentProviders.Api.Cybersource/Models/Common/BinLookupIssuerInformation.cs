using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BinLookupIssuerInformation
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("country")]
    public string? Country { get; set; }

    [JsonProperty("binLength")]
    public string? BinLength { get; set; }

    [JsonProperty("accountPrefix")]
    public string? AccountPrefix { get; set; }

    [JsonProperty("phoneNumber")]
    public string? PhoneNumber { get; set; }
}
