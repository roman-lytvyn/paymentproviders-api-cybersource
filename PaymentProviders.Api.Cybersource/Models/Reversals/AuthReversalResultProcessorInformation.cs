using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AuthReversalResultProcessorInformation
{
    [JsonProperty("transactionId")]
    public string? TransactionId { get; set; }

    [JsonProperty("responseCode")]
    public string? ResponseCode { get; set; }

    [JsonProperty("networkTransactionId")]
    public string? NetworkTransactionId { get; set; }

    [JsonProperty("responseCategoryCode")]
    public string? ResponseCategoryCode { get; set; }

    [JsonProperty("forwardedAcquirerCode")]
    public string? ForwardedAcquirerCode { get; set; }

    [JsonProperty("masterCardServiceCode")]
    public string? MasterCardServiceCode { get; set; }

    [JsonProperty("masterCardServiceReplyCode")]
    public string? MasterCardServiceReplyCode { get; set; }

    [JsonProperty("responseDetails")]
    public string? ResponseDetails { get; set; }

    [JsonProperty("providerResponse")]
    public string? ProviderResponse { get; set; }

    [JsonProperty("network")]
    public Network? Network { get; set; }

    [JsonProperty("transactionLinkIdentifier")]
    public string? TransactionLinkIdentifier { get; set; }
}
