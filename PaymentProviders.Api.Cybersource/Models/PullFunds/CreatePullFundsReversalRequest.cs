using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsReversalRequest
{
    [JsonProperty("clientReferenceInformation")]
    public CreatePullFundsTransferClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("reversalInformation")]
    public CreatePullFundsReversalReversalInformation? ReversalInformation { get; set; }
}
