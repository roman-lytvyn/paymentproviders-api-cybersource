using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class CreateQueryApiResultLinks
{
    [JsonProperty("self")]
    public CreateQueryApiResultLinksSelf? Self { get; set; }
}
