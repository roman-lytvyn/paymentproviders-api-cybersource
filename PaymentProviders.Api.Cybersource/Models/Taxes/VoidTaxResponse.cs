using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class VoidTaxResponse
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public IncrementAuthResultClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("voidAmountDetails")]
    public VoidTaxResultVoidAmountDetails? VoidAmountDetails { get; set; }
}
