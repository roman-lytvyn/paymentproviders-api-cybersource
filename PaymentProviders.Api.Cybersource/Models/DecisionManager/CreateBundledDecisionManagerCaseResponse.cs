using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCaseResponse
{
    [JsonProperty("_links")]
    public Links? Links { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("submitTimeLocal")]
    public string? SubmitTimeLocal { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("riskInformation")]
    public CreatePaymentResultRiskInformation? RiskInformation { get; set; }

    [JsonProperty("paymentInformation")]
    public CreateBundledDecisionManagerCaseResultPaymentInformation? PaymentInformation { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public CreateBundledDecisionManagerCaseResultClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("orderInformation")]
    public CreateBundledDecisionManagerCaseResultOrderInformation? OrderInformation { get; set; }

    [JsonProperty("consumerAuthenticationInformation")]
    public CreateBundledDecisionManagerCaseResultConsumerAuthenticationInformation? ConsumerAuthenticationInformation { get; set; }

    [JsonProperty("watchlistScreeningInformation")]
    public CreatePaymentResultWatchlistScreeningInformation? WatchlistScreeningInformation { get; set; }

    [JsonProperty("errorInformation")]
    public CreateBundledDecisionManagerCaseResultErrorInformation? ErrorInformation { get; set; }
}
