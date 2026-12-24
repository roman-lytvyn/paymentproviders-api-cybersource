using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AuthReversalClientReferenceInformationPartner
{
    [JsonProperty("developerId")]
    public string? DeveloperId { get; set; }

    [JsonProperty("solutionId")]
    public string? SolutionId { get; set; }

    [JsonProperty("thirdPartyCertificationNumber")]
    public string? ThirdPartyCertificationNumber { get; set; }
}
