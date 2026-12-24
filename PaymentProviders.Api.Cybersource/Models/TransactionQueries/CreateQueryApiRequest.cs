using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateQueryApiRequest
{
    [JsonProperty("clientReferenceInformation")]
    public CreateQueryApiClientReferenceInformation? ClientReferenceInformation { get; set; }
}
