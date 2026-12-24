using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateFxRatesClientReferenceInformationPartner
{
    [JsonProperty("developerId")]
    public string? DeveloperId { get; set; }

    [JsonProperty("solutionId")]
    public string? SolutionId { get; set; }
}
