using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionSummariesProcessorInformation
{
    [JsonProperty("processor")]
    public Processor? Processor { get; set; }

    [JsonProperty("providerTransactionId")]
    public string? ProviderTransactionId { get; set; }

    [JsonProperty("approvalCode")]
    public string? ApprovalCode { get; set; }

    [JsonProperty("eventStatus")]
    public string? EventStatus { get; set; }

    [JsonProperty("retrievalReferenceNumber")]
    public string? RetrievalReferenceNumber { get; set; }
}
