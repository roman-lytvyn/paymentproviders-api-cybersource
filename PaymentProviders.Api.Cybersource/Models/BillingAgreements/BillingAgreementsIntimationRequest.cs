using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsIntimationRequest
{
    [JsonProperty("clientReferenceInformation")]
    public ClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("installmentInformation")]
    public BillingAgreementsRegistrationInstallmentInformation? InstallmentInformation { get; set; }

    [JsonProperty("merchantInformation")]
    public BillingAgreementsRegistrationMerchantInformation? MerchantInformation { get; set; }

    [JsonProperty("orderInformation")]
    public BillingAgreementsRegistrationOrderInformation? OrderInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public BillingAgreementsRegistrationPaymentInformation? PaymentInformation { get; set; }
}
