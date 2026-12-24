using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ClientReferenceInformationPartner
{
    [JsonProperty("originalTransactionId")]
    public string? OriginalTransactionId { get; set; }

    [JsonProperty("developerId")]
    public string? DeveloperId { get; set; }

    [JsonProperty("solutionId")]
    public string? SolutionId { get; set; }
}
