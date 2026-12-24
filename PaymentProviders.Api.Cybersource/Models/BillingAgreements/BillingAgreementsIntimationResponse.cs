using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class BillingAgreementsIntimationResponse
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("processorInformation")]
    public BillingAgreementsIntimationResultProcessorInformation? ProcessorInformation { get; set; }

    [JsonProperty("installmentInformation")]
    public BillingAgreementsRegistrationResultInstallmentInformation? InstallmentInformation { get; set; }
}
