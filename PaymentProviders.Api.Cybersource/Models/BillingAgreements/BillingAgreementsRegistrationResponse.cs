using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsRegistrationResponse
{
    [JsonProperty("_links")]
    public BillingAgreementsRegistrationResultLinks? Links { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("processorInformation")]
    public BillingAgreementsRegistrationResultProcessorInformation? ProcessorInformation { get; set; }

    [JsonProperty("installmentInformation")]
    public BillingAgreementsRegistrationResultInstallmentInformation? InstallmentInformation { get; set; }

    [JsonProperty("agreementInformation")]
    public BillingAgreementsRegistrationResultAgreementInformation? AgreementInformation { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public BillingAgreementsRegistrationResultClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("riskInformation")]
    public BillingAgreementsRegistrationResultRiskInformation? RiskInformation { get; set; }

    [JsonProperty("reconciliationId")]
    public string? ReconciliationId { get; set; }
}
