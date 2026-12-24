using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCaseRequest
{
    [JsonProperty("clientReferenceInformation")]
    public CreateBundledDecisionManagerCaseClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("processorInformation")]
    public CreateBundledDecisionManagerCaseProcessorInformation? ProcessorInformation { get; set; }

    [JsonProperty("processingInformation")]
    public CreateBundledDecisionManagerCaseProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public CreateBundledDecisionManagerCasePaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("orderInformation")]
    public CreateBundledDecisionManagerCaseOrderInformation? OrderInformation { get; set; }

    [JsonProperty("buyerInformation")]
    public CreateBundledDecisionManagerCaseBuyerInformation? BuyerInformation { get; set; }

    [JsonProperty("deviceInformation")]
    public CreateBundledDecisionManagerCaseDeviceInformation? DeviceInformation { get; set; }

    [JsonProperty("riskInformation")]
    public CreateBundledDecisionManagerCaseRiskInformation? RiskInformation { get; set; }

    [JsonProperty("travelInformation")]
    public CreateBundledDecisionManagerCaseTravelInformation? TravelInformation { get; set; }

    [JsonProperty("recipientInformation")]
    public CreateBundledDecisionManagerCaseRecipientInformation? RecipientInformation { get; set; }

    [JsonProperty("senderInformation")]
    public CreateBundledDecisionManagerCaseSenderInformation? SenderInformation { get; set; }

    [JsonProperty("aggregatorInformation")]
    public CreateBundledDecisionManagerCaseAggregatorInformation? AggregatorInformation { get; set; }

    [JsonProperty("merchantDefinedInformation")]
    public List<CreateBundledDecisionManagerCaseMerchantDefinedInformation>? MerchantDefinedInformation { get; set; }

    [JsonProperty("merchantInformation")]
    public CreateBundledDecisionManagerCaseMerchantInformation? MerchantInformation { get; set; }

    [JsonProperty("acquirerInformation")]
    public CreateBundledDecisionManagerCaseAcquirerInformation? AcquirerInformation { get; set; }

    [JsonProperty("recurringPaymentInformation")]
    public RecurringPaymentInformation? RecurringPaymentInformation { get; set; }

    [JsonProperty("consumerAuthenticationInformation")]
    public CreateBundledDecisionManagerCaseConsumerAuthenticationInformation? ConsumerAuthenticationInformation { get; set; }

    [JsonProperty("watchlistScreeningInformation")]
    public WatchlistScreeningInformation? WatchlistScreeningInformation { get; set; }

    [JsonProperty("tokenInformation")]
    public CreateBundledDecisionManagerCaseTokenInformation? TokenInformation { get; set; }
}
