using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SaveAsymEgressKeyRequest
{
    [JsonProperty("clientReferenceInformation")]
    public SaveSymEgressKeyClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("clientRequestAction")]
    public string? ClientRequestAction { get; set; }

    [JsonProperty("keyInformation")]
    public SaveAsymEgressKeyKeyInformation? KeyInformation { get; set; }
}
