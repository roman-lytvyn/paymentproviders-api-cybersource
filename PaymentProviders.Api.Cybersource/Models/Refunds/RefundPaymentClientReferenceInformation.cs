using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class RefundPaymentClientReferenceInformation
{
    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("reconciliationId")]
    public string? ReconciliationId { get; set; }

    [JsonProperty("returnReconciliationId")]
    public string? ReturnReconciliationId { get; set; }

    [JsonProperty("pausedRequestId")]
    public string? PausedRequestId { get; set; }

    [JsonProperty("transactionId")]
    public string? TransactionId { get; set; }

    [JsonProperty("comments")]
    public string? Comments { get; set; }

    [JsonProperty("partner")]
    public Partner? Partner { get; set; }

    [JsonProperty("applicationName")]
    public string? ApplicationName { get; set; }

    [JsonProperty("applicationVersion")]
    public string? ApplicationVersion { get; set; }

    [JsonProperty("applicationUser")]
    public string? ApplicationUser { get; set; }
}
