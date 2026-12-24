using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ConsumerAuthenticationInformationStrongAuthentication
{
    [JsonProperty("issuerInformation")]
    public ConsumerAuthenticationInformationStrongAuthenticationIssuerInformation? IssuerInformation { get; set; }

    [JsonProperty("outageExemptionIndicator")]
    public string? OutageExemptionIndicator { get; set; }
}
