using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class VoidTaxRequest
{
    [JsonProperty("clientReferenceInformation")]
    public VoidTaxClientReferenceInformation? ClientReferenceInformation { get; set; }
}
