using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class StrongAuthenticationIssuerInformation
{
    [JsonProperty("exemptionDataRaw")]
    public string? ExemptionDataRaw { get; set; }
}
