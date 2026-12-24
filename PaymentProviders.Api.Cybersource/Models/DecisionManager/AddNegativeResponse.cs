using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class AddNegativeResponse
{
    [JsonProperty("_links")]
    public IncrementAuthResultLinks? Links { get; set; }

    [JsonProperty("clientReferenceInformaton")]
    public CreateBundledDecisionManagerCaseResultClientReferenceInformation? ClientReferenceInformaton { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }
}
