using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetTransactionResponse
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("rootId")]
    public string? RootId { get; set; }

    [JsonProperty("reconciliationId")]
    public string? ReconciliationId { get; set; }

    [JsonProperty("merchantId")]
    public string? MerchantId { get; set; }

    [JsonProperty("submitTimeUTC")]
    public string? SubmitTimeUTC { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("applicationInformation")]
    public ApplicationInformation? ApplicationInformation { get; set; }

    [JsonProperty("bankAccountValidation")]
    public BankAccountValidation? BankAccountValidation { get; set; }

    [JsonProperty("buyerInformation")]
    public GetTransactionResultBuyerInformation? BuyerInformation { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public GetTransactionResultClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("consumerAuthenticationInformation")]
    public GetTransactionResultConsumerAuthenticationInformation? ConsumerAuthenticationInformation { get; set; }

    [JsonProperty("deviceInformation")]
    public GetTransactionResultDeviceInformation? DeviceInformation { get; set; }

    [JsonProperty("errorInformation")]
    public GetTransactionResultErrorInformation? ErrorInformation { get; set; }

    [JsonProperty("installmentInformation")]
    public GetTransactionResultInstallmentInformation? InstallmentInformation { get; set; }

    [JsonProperty("fraudMarkingInformation")]
    public FraudMarkingInformation? FraudMarkingInformation { get; set; }

    [JsonProperty("healthCareInformation")]
    public HealthCareInformation? HealthCareInformation { get; set; }

    [JsonProperty("travelInformation")]
    public GetTransactionResultTravelInformation? TravelInformation { get; set; }

    [JsonProperty("merchantDefinedInformation")]
    public List<MerchantDefinedInformation>? MerchantDefinedInformation { get; set; }

    [JsonProperty("merchantInformation")]
    public GetTransactionResultMerchantInformation? MerchantInformation { get; set; }

    [JsonProperty("orderInformation")]
    public GetTransactionResultOrderInformation? OrderInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public GetTransactionResultPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("paymentInsightsInformation")]
    public PaymentInsightsInformation? PaymentInsightsInformation { get; set; }

    [JsonProperty("payoutOptions")]
    public GetTransactionResultPayoutOptions? PayoutOptions { get; set; }

    [JsonProperty("unscheduledPaymentInformation")]
    public UnscheduledPaymentInformation? UnscheduledPaymentInformation { get; set; }

    [JsonProperty("processingInformation")]
    public GetTransactionResultProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("processorInformation")]
    public GetTransactionResultProcessorInformation? ProcessorInformation { get; set; }

    [JsonProperty("acquirerInformation")]
    public GetTransactionResultAcquirerInformation? AcquirerInformation { get; set; }

    [JsonProperty("recurringPaymentInformation")]
    public GetTransactionResultRecurringPaymentInformation? RecurringPaymentInformation { get; set; }

    [JsonProperty("pointOfSaleInformation")]
    public GetTransactionResultPointOfSaleInformation? PointOfSaleInformation { get; set; }

    [JsonProperty("riskInformation")]
    public GetTransactionResultRiskInformation? RiskInformation { get; set; }

    [JsonProperty("senderInformation")]
    public GetTransactionResultSenderInformation? SenderInformation { get; set; }

    [JsonProperty("tokenInformation")]
    public GetTransactionResultTokenInformation? TokenInformation { get; set; }

    [JsonProperty("_links")]
    public GetTransactionResultLinks? Links { get; set; }
}
