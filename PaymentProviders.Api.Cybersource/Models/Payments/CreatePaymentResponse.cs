using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePaymentResponse
{
    [JsonProperty("_links")]
    public Links? Links { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("createTimeUtc")]
    public string? CreateTimeUtc { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("reconciliationId")]
    public string? ReconciliationId { get; set; }

    [JsonProperty("errorInformation")]
    public ErrorInformation? ErrorInformation { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public CreatePaymentResultClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("processingInformation")]
    public CreatePaymentResultProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("processorInformation")]
    public CreatePaymentResultProcessorInformation? ProcessorInformation { get; set; }

    [JsonProperty("issuerInformation")]
    public CreatePaymentResultIssuerInformation? IssuerInformation { get; set; }

    [JsonProperty("paymentAccountInformation")]
    public PaymentAccountInformation? PaymentAccountInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public CreatePaymentResultPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("paymentInsightsInformation")]
    public PaymentInsightsInformation? PaymentInsightsInformation { get; set; }

    [JsonProperty("orderInformation")]
    public CreatePaymentResultOrderInformation? OrderInformation { get; set; }

    [JsonProperty("pointOfSaleInformation")]
    public CreatePaymentResultPointOfSaleInformation? PointOfSaleInformation { get; set; }

    [JsonProperty("installmentInformation")]
    public CreatePaymentResultInstallmentInformation? InstallmentInformation { get; set; }

    [JsonProperty("tokenInformation")]
    public CreatePaymentResultTokenInformation? TokenInformation { get; set; }

    [JsonProperty("buyerInformation")]
    public CreatePaymentResultBuyerInformation? BuyerInformation { get; set; }

    [JsonProperty("riskInformation")]
    public CreatePaymentResultRiskInformation? RiskInformation { get; set; }

    [JsonProperty("consumerAuthenticationInformation")]
    public CreatePaymentResultConsumerAuthenticationInformation? ConsumerAuthenticationInformation { get; set; }

    [JsonProperty("merchantInformation")]
    public CreatePaymentResultMerchantInformation? MerchantInformation { get; set; }

    [JsonProperty("clearingInformation")]
    public ClearingInformation? ClearingInformation { get; set; }

    [JsonProperty("embeddedActions")]
    public EmbeddedActions? EmbeddedActions { get; set; }

    [JsonProperty("watchlistScreeningInformation")]
    public CreatePaymentResultWatchlistScreeningInformation? WatchlistScreeningInformation { get; set; }
}
