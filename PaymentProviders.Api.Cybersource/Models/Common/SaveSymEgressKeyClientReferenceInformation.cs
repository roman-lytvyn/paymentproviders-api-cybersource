using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class SaveSymEgressKeyClientReferenceInformation
{
    [JsonProperty("code")]
    public string? Code { get; set; }
}
