using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreatePaymentRequest
{
    [JsonProperty("clientReferenceInformation")]
    public ClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("processingInformation")]
    public ProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("issuerInformation")]
    public IssuerInformation? IssuerInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public PaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("orderInformation")]
    public OrderInformation? OrderInformation { get; set; }

    [JsonProperty("orderHistory")]
    public List<OrderHistory>? OrderHistory { get; set; }

    [JsonProperty("buyerInformation")]
    public BuyerInformation? BuyerInformation { get; set; }

    [JsonProperty("senderInformation")]
    public SenderInformation? SenderInformation { get; set; }

    [JsonProperty("recipientInformation")]
    public RecipientInformation? RecipientInformation { get; set; }

    [JsonProperty("deviceInformation")]
    public DeviceInformation? DeviceInformation { get; set; }

    [JsonProperty("merchantInformation")]
    public MerchantInformation? MerchantInformation { get; set; }

    [JsonProperty("aggregatorInformation")]
    public AggregatorInformation? AggregatorInformation { get; set; }

    [JsonProperty("consumerAuthenticationInformation")]
    public ConsumerAuthenticationInformation? ConsumerAuthenticationInformation { get; set; }

    [JsonProperty("pointOfSaleInformation")]
    public PointOfSaleInformation? PointOfSaleInformation { get; set; }

    [JsonProperty("merchantDefinedInformation")]
    public List<MerchantDefinedInformation>? MerchantDefinedInformation { get; set; }

    [JsonProperty("merchantDefinedSecureInformation")]
    public MerchantDefinedSecureInformation? MerchantDefinedSecureInformation { get; set; }

    [JsonProperty("installmentInformation")]
    public InstallmentInformation? InstallmentInformation { get; set; }

    [JsonProperty("travelInformation")]
    public TravelInformation? TravelInformation { get; set; }

    [JsonProperty("healthCareInformation")]
    public HealthCareInformation? HealthCareInformation { get; set; }

    [JsonProperty("promotionInformation")]
    public PromotionInformation? PromotionInformation { get; set; }

    [JsonProperty("tokenInformation")]
    public TokenInformation? TokenInformation { get; set; }

    [JsonProperty("invoiceDetails")]
    public CreatePaymentInvoiceDetails? InvoiceDetails { get; set; }

    [JsonProperty("processorInformation")]
    public ProcessorInformation? ProcessorInformation { get; set; }

    [JsonProperty("agreementInformation")]
    public AgreementInformation? AgreementInformation { get; set; }

    [JsonProperty("riskInformation")]
    public RiskInformation? RiskInformation { get; set; }

    [JsonProperty("acquirerInformation")]
    public AcquirerInformation? AcquirerInformation { get; set; }

    [JsonProperty("recurringPaymentInformation")]
    public RecurringPaymentInformation? RecurringPaymentInformation { get; set; }

    [JsonProperty("unscheduledPaymentInformation")]
    public UnscheduledPaymentInformation? UnscheduledPaymentInformation { get; set; }

    [JsonProperty("hostedPaymentInformation")]
    public HostedPaymentInformation? HostedPaymentInformation { get; set; }

    [JsonProperty("watchlistScreeningInformation")]
    public WatchlistScreeningInformation? WatchlistScreeningInformation { get; set; }
}
