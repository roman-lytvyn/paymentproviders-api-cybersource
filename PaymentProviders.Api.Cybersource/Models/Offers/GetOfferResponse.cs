using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetOfferResponse
{
    [JsonProperty("clientReferenceInformation")]
    public GetOfferResultClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("errorInformation")]
    public CreateOfferResultErrorInformation? ErrorInformation { get; set; }

    [JsonProperty("orderInformation")]
    public CreateOfferResultOrderInformation? OrderInformation { get; set; }
}
