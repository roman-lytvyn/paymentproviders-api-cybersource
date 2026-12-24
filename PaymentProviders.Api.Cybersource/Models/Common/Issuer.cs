using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class Issuer
{
    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("shortDescription")]
    public string? ShortDescription { get; set; }

    [JsonProperty("longDescription")]
    public string? LongDescription { get; set; }

    [JsonProperty("email")]
    public string? Email { get; set; }

    [JsonProperty("phoneNumber")]
    public string? PhoneNumber { get; set; }

    [JsonProperty("url")]
    public string? Url { get; set; }

    [JsonProperty("privacyPolicyUrl")]
    public string? PrivacyPolicyUrl { get; set; }

    [JsonProperty("capabilities")]
    public Capabilities? Capabilities { get; set; }

    [JsonProperty("bankApplications")]
    public List<BankApplications>? BankApplications { get; set; }
}
