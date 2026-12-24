using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class TransactionSummaries
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("merchantId")]
    public string? MerchantId { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("applicationInformation")]
    public TransactionSummariesApplicationInformation? ApplicationInformation { get; set; }

    [JsonProperty("buyerInformation")]
    public CreateOrderResultBuyerInformation? BuyerInformation { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public TransactionSummariesClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("consumerAuthenticationInformation")]
    public TransactionSummariesConsumerAuthenticationInformation? ConsumerAuthenticationInformation { get; set; }

    [JsonProperty("deviceInformation")]
    public ValidateAuthenticationResultsDeviceInformation? DeviceInformation { get; set; }

    [JsonProperty("errorInformation")]
    public TransactionSummariesErrorInformation? ErrorInformation { get; set; }

    [JsonProperty("fraudMarkingInformation")]
    public FraudMarkingInformation? FraudMarkingInformation { get; set; }

    [JsonProperty("merchantDefinedInformation")]
    public List<MerchantDefinedInformation>? MerchantDefinedInformation { get; set; }

    [JsonProperty("merchantInformation")]
    public TransactionSummariesMerchantInformation? MerchantInformation { get; set; }

    [JsonProperty("orderInformation")]
    public TransactionSummariesOrderInformation? OrderInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public TransactionSummariesPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("processingInformation")]
    public TransactionSummariesProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("processorInformation")]
    public TransactionSummariesProcessorInformation? ProcessorInformation { get; set; }

    [JsonProperty("acquirerInformation")]
    public TransactionSummariesAcquirerInformation? AcquirerInformation { get; set; }

    [JsonProperty("pointOfSaleInformation")]
    public TransactionSummariesPointOfSaleInformation? PointOfSaleInformation { get; set; }

    [JsonProperty("riskInformation")]
    public TransactionSummariesRiskInformation? RiskInformation { get; set; }

    [JsonProperty("travelInformation")]
    public TransactionSummariesTravelInformation? TravelInformation { get; set; }

    [JsonProperty("_links")]
    public TransactionSummariesLinks? Links { get; set; }
}
