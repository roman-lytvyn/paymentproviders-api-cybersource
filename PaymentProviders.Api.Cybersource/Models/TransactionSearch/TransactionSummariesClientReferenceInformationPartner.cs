using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionSummariesClientReferenceInformationPartner
{
    [JsonProperty("solutionId")]
    public string? SolutionId { get; set; }
}
