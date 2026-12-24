using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class VoidTaxClientReferenceInformationPartner
{
    [JsonProperty("solutionId")]
    public string? SolutionId { get; set; }

    [JsonProperty("developerId")]
    public string? DeveloperId { get; set; }
}
