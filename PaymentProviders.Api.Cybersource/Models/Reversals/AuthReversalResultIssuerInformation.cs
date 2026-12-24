using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AuthReversalResultIssuerInformation
{
    [JsonProperty("responseCode")]
    public string? ResponseCode { get; set; }
}
