using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateBundledDecisionManagerCaseResultClientReferenceInformation
{
    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("comments")]
    public string? Comments { get; set; }

    [JsonProperty("partner")]
    public CreateBundledDecisionManagerCaseClientReferenceInformationPartner? Partner { get; set; }
}
