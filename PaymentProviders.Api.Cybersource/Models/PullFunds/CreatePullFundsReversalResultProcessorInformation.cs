using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsReversalResultProcessorInformation
{
    [JsonProperty("systemTraceAuditNumber")]
    public string? SystemTraceAuditNumber { get; set; }

    [JsonProperty("approvalCode")]
    public string? ApprovalCode { get; set; }

    [JsonProperty("responseCode")]
    public string? ResponseCode { get; set; }

    [JsonProperty("transactionId")]
    public string? TransactionId { get; set; }
}
