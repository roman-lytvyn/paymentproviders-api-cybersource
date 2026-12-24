using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePullFundsRefundResultProcessorInformation
{
    [JsonProperty("systemTraceAuditNumber")]
    public string? SystemTraceAuditNumber { get; set; }

    [JsonProperty("transactionId")]
    public string? TransactionId { get; set; }
}
