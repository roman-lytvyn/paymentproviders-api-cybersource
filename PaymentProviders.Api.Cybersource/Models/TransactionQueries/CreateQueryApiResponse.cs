using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateQueryApiResponse
{
    [JsonProperty("id")]
    public string? Id { get; set; }

    [JsonProperty("status")]
    public string? Status { get; set; }

    [JsonProperty("submitTimeStampUtc")]
    public string? SubmitTimeStampUtc { get; set; }

    [JsonProperty("_links")]
    public CreateQueryApiResultLinks? Links { get; set; }

    [JsonProperty("transactions")]
    public List<Transactions>? Transactions { get; set; }

    [JsonProperty("clientReferenceInformation")]
    public CreateQueryApiResultClientReferenceInformation? ClientReferenceInformation { get; set; }

    [JsonProperty("errorInformation")]
    public CreateQueryApiResultErrorInformation? ErrorInformation { get; set; }
}
