using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TermsAndConditions
{
    [JsonProperty("url")]
    public string? Url { get; set; }
}
