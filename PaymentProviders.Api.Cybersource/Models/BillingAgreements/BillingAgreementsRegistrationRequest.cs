using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsRegistrationRequest
{
    [JsonProperty("agreementInformation")]
    public BillingAgreementsRegistrationAgreementInformation? AgreementInformation { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public BillingAgreementsRegistrationClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("aggregatorInformation")]
    public BillingAgreementsRegistrationAggregatorInformation? AggregatorInformation { get; set; }

    [JsonProperty("consumerAuthenticationInformation")]
    public BillingAgreementsRegistrationConsumerAuthenticationInformation? ConsumerAuthenticationInformation { get; set; }

    [JsonProperty("deviceInformation")]
    public BillingAgreementsRegistrationDeviceInformation? DeviceInformation { get; set; }

    [JsonProperty("installmentInformation")]
    public BillingAgreementsRegistrationInstallmentInformation? InstallmentInformation { get; set; }

    [JsonProperty("merchantInformation")]
    public BillingAgreementsRegistrationMerchantInformation? MerchantInformation { get; set; }

    [JsonProperty("orderInformation")]
    public BillingAgreementsRegistrationOrderInformation? OrderInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public BillingAgreementsRegistrationPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("processingInformation")]
    public BillingAgreementsRegistrationProcessingInformation? ProcessingInformation { get; set; }

    [JsonProperty("buyerInformation")]
    public BillingAgreementsRegistrationBuyerInformation? BuyerInformation { get; set; }
}
