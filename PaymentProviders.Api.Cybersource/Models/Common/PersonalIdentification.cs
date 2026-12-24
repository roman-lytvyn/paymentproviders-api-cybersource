using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PersonalIdentification
{
    [JsonProperty("type")]
    public string? Type { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("issuedBy")]
    public string? IssuedBy { get; set; }

    [JsonProperty("verificationResults")]
    public string? VerificationResults { get; set; }
}
