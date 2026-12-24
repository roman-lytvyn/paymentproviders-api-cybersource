using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCaseClientReferenceInformationPartner
{
    [JsonProperty("developerId")]
    public string? DeveloperId { get; set; }

    [JsonProperty("solutionId")]
    public string? SolutionId { get; set; }
}
