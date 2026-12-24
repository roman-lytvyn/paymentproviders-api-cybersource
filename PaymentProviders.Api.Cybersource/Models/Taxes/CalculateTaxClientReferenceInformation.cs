using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CalculateTaxClientReferenceInformation
{
    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("partner")]
    public CreateBundledDecisionManagerCaseClientReferenceInformationPartner? Partner { get; set; }

    [JsonProperty("comments")]
    public string? Comments { get; set; }
}
