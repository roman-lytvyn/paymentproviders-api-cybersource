using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class IncrementAuthResultClientReferenceInformation
{
    [JsonProperty("code")]
    public string? Code { get; set; }
}
