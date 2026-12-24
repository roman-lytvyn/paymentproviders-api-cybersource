using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CalculateTaxResponse
{
    [JsonProperty("_links")]
    public CalculateTaxResultLinks? Links { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public CreatePaymentResultClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("taxInformation")]
    public CalculateTaxResultTaxInformation? TaxInformation { get; set; }

    [JsonProperty("orderInformation")]
    public CalculateTaxResultOrderInformation? OrderInformation { get; set; }
}
