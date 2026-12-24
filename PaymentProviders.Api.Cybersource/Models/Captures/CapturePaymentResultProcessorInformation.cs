using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CapturePaymentResultProcessorInformation
{
    [JsonProperty("transactionId")]
    public string? TransactionId { get; set; }

    [JsonProperty("networkTransactionId")]
    public string? NetworkTransactionId { get; set; }

    [JsonProperty("responseDetails")]
    public string? ResponseDetails { get; set; }

    [JsonProperty("responseCode")]
    public string? ResponseCode { get; set; }

    [JsonProperty("providerResponse")]
    public string? ProviderResponse { get; set; }

    [JsonProperty("updateTimeUtc")]
    public string? UpdateTimeUtc { get; set; }

    [JsonProperty("network")]
    public Network? Network { get; set; }
}
