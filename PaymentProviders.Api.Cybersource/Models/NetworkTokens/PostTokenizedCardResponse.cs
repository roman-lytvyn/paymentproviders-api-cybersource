using Newtonsoft.Json;

namespace PaymentProviders.Api.Cybersource.Models;

public class PostTokenizedCardResponse
{
    [JsonProperty("_links")]
    public PostTokenizedCardResultLinks? Links { get; set; }

    [JsonProperty("tokenizedCard")]
    public PostTokenizedCardResultTokenizedCard? TokenizedCard { get; set; }
}
