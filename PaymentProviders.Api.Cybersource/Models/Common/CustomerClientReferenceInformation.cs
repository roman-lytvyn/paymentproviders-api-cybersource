using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CustomerClientReferenceInformation
{
    [JsonProperty("code")]
    public string? Code { get; set; }
}
