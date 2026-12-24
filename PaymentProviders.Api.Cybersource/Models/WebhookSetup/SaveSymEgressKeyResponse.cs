using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SaveSymEgressKeyResponse
{
    [JsonProperty("submitTimeUtc")]
    public string? SubmitTimeUtc { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public SaveSymEgressKeyClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("keyInformation")]
    public SaveSymEgressKeyResultKeyInformation? KeyInformation { get; set; }
}
