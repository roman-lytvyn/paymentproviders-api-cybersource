using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PostTokenizedCardResultLinks
{
    [JsonProperty("self")]
    public PostTokenizedCardResultLinksSelf? Self { get; set; }
}
