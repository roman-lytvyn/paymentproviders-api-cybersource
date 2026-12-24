using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCaseClientReferenceInformation
{
    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("pausedRequestId")]
    public string? PausedRequestId { get; set; }

    [JsonProperty("comments")]
    public string? Comments { get; set; }

    [JsonProperty("partner")]
    public CreateBundledDecisionManagerCaseClientReferenceInformationPartner? Partner { get; set; }
}
