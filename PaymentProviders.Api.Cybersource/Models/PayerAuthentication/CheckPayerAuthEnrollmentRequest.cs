using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CheckPayerAuthEnrollmentRequest
{
    [JsonProperty("clientReferenceInformation")]
    public CreateBundledDecisionManagerCaseClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("orderInformation")]
    public CheckPayerAuthEnrollmentOrderInformation? OrderInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public CheckPayerAuthEnrollmentPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("processingInformation")]
    public PayerAuthSetupProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("tokenInformation")]
    public PayerAuthSetupTokenInformation? TokenInformation { get; set; }

    [JsonProperty("buyerInformation")]
    public CheckPayerAuthEnrollmentBuyerInformation? BuyerInformation { get; set; }

    [JsonProperty("deviceInformation")]
    public CheckPayerAuthEnrollmentDeviceInformation? DeviceInformation { get; set; }

    [JsonProperty("merchantInformation")]
    public CheckPayerAuthEnrollmentMerchantInformation? MerchantInformation { get; set; }

    [JsonProperty("acquirerInformation")]
    public CreateBundledDecisionManagerCaseAcquirerInformation? AcquirerInformation { get; set; }

    [JsonProperty("recurringPaymentInformation")]
    public RecurringPaymentInformation? RecurringPaymentInformation { get; set; }

    [JsonProperty("consumerAuthenticationInformation")]
    public CheckPayerAuthEnrollmentConsumerAuthenticationInformation? ConsumerAuthenticationInformation { get; set; }

    [JsonProperty("riskInformation")]
    public CheckPayerAuthEnrollmentRiskInformation? RiskInformation { get; set; }

    [JsonProperty("travelInformation")]
    public CheckPayerAuthEnrollmentTravelInformation? TravelInformation { get; set; }

    [JsonProperty("merchantDefinedInformation")]
    public List<CreateBundledDecisionManagerCaseMerchantDefinedInformation>? MerchantDefinedInformation { get; set; }
}
