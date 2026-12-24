using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateQueryApiResultClientReferenceInformation
{
    [JsonProperty("code")]
    public string? Code { get; set; }
}
