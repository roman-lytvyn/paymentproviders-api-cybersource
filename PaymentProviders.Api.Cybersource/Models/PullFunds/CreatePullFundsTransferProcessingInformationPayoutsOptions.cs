using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsTransferProcessingInformationPayoutsOptions
{
    [JsonProperty("retrievalReferenceNumber")]
    public string? RetrievalReferenceNumber { get; set; }
}
