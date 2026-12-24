using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateFxRatesClientReferenceInformation
{
    [JsonProperty("applicationName")]
    public string? ApplicationName { get; set; }

    [JsonProperty("applicationVersion")]
    public string? ApplicationVersion { get; set; }

    [JsonProperty("applicationUser")]
    public string? ApplicationUser { get; set; }

    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("partner")]
    public CreateFxRatesClientReferenceInformationPartner? Partner { get; set; }
}
