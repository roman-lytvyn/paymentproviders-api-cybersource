using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class VoidTaxClientReferenceInformation
{
    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("comments")]
    public string? Comments { get; set; }

    [JsonProperty("partner")]
    public VoidTaxClientReferenceInformationPartner? Partner { get; set; }
}
