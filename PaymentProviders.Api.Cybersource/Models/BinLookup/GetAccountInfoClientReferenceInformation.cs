using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class GetAccountInfoClientReferenceInformation
{
    [JsonProperty("partner")]
    public CreateBundledDecisionManagerCaseClientReferenceInformationPartner? Partner { get; set; }

    [JsonProperty("applicationName")]
    public string? ApplicationName { get; set; }

    [JsonProperty("applicationVersion")]
    public string? ApplicationVersion { get; set; }

    [JsonProperty("applicationUser")]
    public string? ApplicationUser { get; set; }
}
