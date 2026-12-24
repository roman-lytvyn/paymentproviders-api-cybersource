using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResultClientReferenceInformationPartner
{
    [JsonProperty("solutionId")]
    public string? SolutionId { get; set; }

    [JsonProperty("thirdPartyCertificationNumber")]
    public string? ThirdPartyCertificationNumber { get; set; }
}
