using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class ValidateAuthenticationResultsResponse
{
    [JsonProperty("_links")]
    public IncrementAuthResultLinks? Links { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public CreateBundledDecisionManagerCaseResultClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("consumerAuthenticationInformation")]
    public ValidateAuthenticationResultsResultConsumerAuthenticationInformation? ConsumerAuthenticationInformation { get; set; }

    [JsonProperty("errorInformation")]
    public CheckPayerAuthEnrollmentResultErrorInformation? ErrorInformation { get; set; }
}
