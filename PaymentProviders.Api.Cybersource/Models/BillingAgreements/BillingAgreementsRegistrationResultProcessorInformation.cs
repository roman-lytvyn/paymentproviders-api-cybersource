using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsRegistrationResultProcessorInformation
{
    [JsonProperty("approvalCode")]
    public string? ApprovalCode { get; set; }

    [JsonProperty("responseCode")]
    public string? ResponseCode { get; set; }

    [JsonProperty("transactionId")]
    public string? TransactionId { get; set; }

    [JsonProperty("responseDetails")]
    public string? ResponseDetails { get; set; }

    [JsonProperty("reasonCode")]
    public string? ReasonCode { get; set; }
}
