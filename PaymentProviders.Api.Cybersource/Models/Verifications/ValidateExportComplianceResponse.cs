using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ValidateExportComplianceResponse
{
    [JsonProperty("_links")]
    public IncrementAuthResultLinks? Links { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("submitTimeLocal")]
    public string? SubmitTimeLocal { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public CreateBundledDecisionManagerCaseResultClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("exportComplianceInformation")]
    public CreatePaymentResultWatchlistScreeningInformation? ExportComplianceInformation { get; set; }

    [JsonProperty("errorInformation")]
    public ValidateExportComplianceResultErrorInformation? ErrorInformation { get; set; }
}
